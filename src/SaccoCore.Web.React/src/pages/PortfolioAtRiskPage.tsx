import { usePortfolioAtRisk } from '../hooks/usePortfolioAtRisk';
import { StatTile } from '../components/StatTile';
import { ParMeter } from '../components/ParMeter';
import { LoadingState } from '../components/LoadingState';
import { ErrorState } from '../components/ErrorState';

const currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

export function PortfolioAtRiskPage() {
  const { data, loading, errors } = usePortfolioAtRisk();

  return (
    <section>
      <h2>Portfolio at Risk</h2>

      {loading && <LoadingState label="Loading portfolio at risk…" />}
      <ErrorState messages={errors} />

      {data && (
        <>
          <div className="kpi-row">
            <StatTile label="Total Outstanding" value={currencyFormatter.format(data.totalOutstanding)} />
            <StatTile label="At Risk Amount" value={currencyFormatter.format(data.atRiskAmount)} />
          </div>

          <div className="panel">
            <h3>PAR Ratio</h3>
            <p className="panel__caption">Share of the outstanding portfolio held by loans in arrears.</p>
            <ParMeter ratio={data.parRatio} />
          </div>
        </>
      )}
    </section>
  );
}
