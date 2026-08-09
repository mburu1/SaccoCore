import { Link } from 'react-router-dom';
import { usePortfolioAtRisk } from '../hooks/usePortfolioAtRisk';
import { useLoanAging } from '../hooks/useLoanAging';
import { StatTile } from '../components/StatTile';
import { ParMeter } from '../components/ParMeter';
import { LoanAgingChart } from '../charts/LoanAgingChart';
import { LoadingState } from '../components/LoadingState';
import { ErrorState } from '../components/ErrorState';

const currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

export function DashboardPage() {
  const par = usePortfolioAtRisk();
  const aging = useLoanAging();

  return (
    <section>
      <h2>Dashboard</h2>

      {par.loading && <LoadingState label="Loading portfolio summary…" />}
      <ErrorState messages={par.errors} />

      {par.data && (
        <>
          <div className="kpi-row">
            <StatTile label="Total Outstanding" value={currencyFormatter.format(par.data.totalOutstanding)} />
            <StatTile label="At Risk Amount" value={currencyFormatter.format(par.data.atRiskAmount)} />
          </div>

          <div className="panel">
            <h3>
              PAR Ratio <Link to="/portfolio-at-risk">Details &rarr;</Link>
            </h3>
            <ParMeter ratio={par.data.parRatio} />
          </div>
        </>
      )}

      <div className="panel">
        <h3>
          Loan Aging <Link to="/loan-aging">Details &rarr;</Link>
        </h3>

        {aging.loading && <LoadingState label="Loading loan aging…" />}
        <ErrorState messages={aging.errors} />

        {!aging.loading && aging.data.length > 0 && <LoanAgingChart data={aging.data} />}
      </div>
    </section>
  );
}
