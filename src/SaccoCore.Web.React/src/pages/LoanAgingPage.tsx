import { useLoanAging } from '../hooks/useLoanAging';
import { LoanAgingChart } from '../charts/LoanAgingChart';
import { LoadingState } from '../components/LoadingState';
import { ErrorState } from '../components/ErrorState';

const currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 });

export function LoanAgingPage() {
  const { data, loading, errors } = useLoanAging();

  return (
    <section>
      <h2>Loan Aging</h2>

      {loading && <LoadingState label="Loading loan aging…" />}
      <ErrorState messages={errors} />

      {!loading && data.length > 0 && (
        <>
          <LoanAgingChart data={data} />

          <table className="data-table">
            <caption>Loan aging by days past due</caption>
            <thead>
              <tr>
                <th>Bucket</th>
                <th>Loans</th>
                <th>Outstanding Amount</th>
              </tr>
            </thead>
            <tbody>
              {data.map((bucket) => (
                <tr key={bucket.bucket}>
                  <td>{bucket.bucket}</td>
                  <td>{bucket.loanCount}</td>
                  <td>{currencyFormatter.format(bucket.amount)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </>
      )}
    </section>
  );
}
