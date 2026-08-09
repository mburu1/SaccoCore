import { useCallback, useEffect, useState } from 'react';
import { reportsApi } from '../api/reportsApi';
import type { PortfolioAtRisk } from '../types/reports';
import { extractErrorMessages } from '../utils/httpError';

interface State {
  data: PortfolioAtRisk | null;
  loading: boolean;
  errors: string[];
}

export function usePortfolioAtRisk() {
  const [state, setState] = useState<State>({ data: null, loading: true, errors: [] });

  const fetchData = useCallback(() => {
    setState((prev) => ({ ...prev, loading: true, errors: [] }));

    reportsApi
      .getPortfolioAtRisk()
      .then((data) => setState({ data, loading: false, errors: [] }))
      .catch((error) => setState({ data: null, loading: false, errors: extractErrorMessages(error) }));
  }, []);

  useEffect(() => {
    fetchData();
  }, [fetchData]);

  return { ...state, refetch: fetchData };
}
