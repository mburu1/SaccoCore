import { useState, type FormEvent } from 'react';
import { useLoanSchedule } from '../hooks/useLoanSchedule';
import { OutstandingBalanceChart } from '../charts/OutstandingBalanceChart';
import { LoadingState } from '../components/LoadingState';
import { ErrorState } from '../components/ErrorState';

const currencyFormatter = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

export function LoanSchedulePage() {
  const [loanIdInput, setLoanIdInput] = useState('');
  const [activeLoanId, setActiveLoanId] = useState<string | null>(null);
  const { data, loading, errors } = useLoanSchedule(activeLoanId);

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setActiveLoanId(loanIdInput.trim() || null);
  }

  return (
    <section>
      <h2>Loan Schedule</h2>

      <form className="inline-form" onSubmit={handleSubmit}>
        <label>
          Loan ID
          <input
            type="text"
            value={loanIdInput}
            onChange={(event) => setLoanIdInput(event.target.value)}
            placeholder="GUID"
          />
        </label>
        <button type="submit" disabled={loading}>
          {loading ? 'Loading…' : 'View Schedule'}
        </button>
      </form>

      {loading && <LoadingState label="Loading schedule…" />}
      <ErrorState messages={errors} />

      {!loading && data.length > 0 && (
        <>
          <OutstandingBalanceChart data={data} />

          <table className="data-table">
            <caption>Amortization schedule</caption>
            <thead>
              <tr>
                <th>#</th>
                <th>Due Date</th>
                <th>Principal</th>
                <th>Interest</th>
                <th>Total</th>
                <th>Outstanding</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              {data.map((entry) => (
                <tr key={entry.installmentNumber}>
                  <td>{entry.installmentNumber}</td>
                  <td>{entry.dueDate}</td>
                  <td>{currencyFormatter.format(entry.principalDue)}</td>
                  <td>{currencyFormatter.format(entry.interestDue)}</td>
                  <td>{currencyFormatter.format(entry.totalDue)}</td>
                  <td>{currencyFormatter.format(entry.outstandingBalance)}</td>
                  <td>{entry.isPaid ? 'Paid' : 'Due'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </>
      )}

      {!loading && activeLoanId && data.length === 0 && errors.length === 0 && (
        <p>No schedule found - the loan may not yet be disbursed.</p>
      )}
    </section>
  );
}
