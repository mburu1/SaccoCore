import { useEffect, useState } from 'react';
import { loansApi } from '../api/loansApi';
import type { AmortizationScheduleEntry } from '../types/loans';
import { extractErrorMessages } from '../utils/httpError';

interface State {
  data: AmortizationScheduleEntry[];
  loading: boolean;
  errors: string[];
}

/** Only fetches once a non-empty loan id is supplied - this page is form-driven, not route-driven. */
export function useLoanSchedule(loanId: string | null) {
  const [state, setState] = useState<State>({ data: [], loading: false, errors: [] });

  useEffect(() => {
    if (!loanId) {
      setState({ data: [], loading: false, errors: [] });
      return;
    }

    let cancelled = false;
    setState({ data: [], loading: true, errors: [] });

    loansApi
      .getSchedule(loanId)
      .then((data) => {
        if (!cancelled) {
          setState({ data, loading: false, errors: [] });
        }
      })
      .catch((error) => {
        if (!cancelled) {
          setState({ data: [], loading: false, errors: extractErrorMessages(error) });
        }
      });

    return () => {
      cancelled = true;
    };
  }, [loanId]);

  return state;
}
