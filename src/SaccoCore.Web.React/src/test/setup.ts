import { cleanup } from '@testing-library/react';
import { afterEach } from 'vitest';
import '@testing-library/jest-dom/vitest';

// RTL's automatic afterEach(cleanup) relies on a global `afterEach`, which isn't registered
// since this project runs Vitest with `globals: false` - so unmount explicitly instead,
// otherwise DOM from one test leaks into the next.
afterEach(() => {
  cleanup();
});
