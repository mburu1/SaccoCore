import { AxiosError, AxiosHeaders } from 'axios';
import { describe, expect, it } from 'vitest';
import { extractErrorMessages } from './httpError';

function makeAxiosError(status: number, data: unknown, hasResponse = true): AxiosError {
  const error = new AxiosError('Request failed', String(status));

  if (hasResponse) {
    error.response = {
      status,
      statusText: '',
      headers: {},
      config: { headers: new AxiosHeaders() },
      data,
    };
  }

  return error;
}

describe('extractErrorMessages', () => {
  it('returns the errors array for a validation failure body', () => {
    const error = makeAxiosError(400, { errors: ['FirstName is required.', 'Email is invalid.'] });

    expect(extractErrorMessages(error)).toEqual(['FirstName is required.', 'Email is invalid.']);
  });

  it('returns the single error message for a not-found/domain-violation body', () => {
    const error = makeAxiosError(404, { error: 'Member not found.' });

    expect(extractErrorMessages(error)).toEqual(['Member not found.']);
  });

  it('returns a connectivity message when there is no response at all', () => {
    const error = makeAxiosError(0, undefined, false);

    expect(extractErrorMessages(error)).toEqual([
      'Could not reach the server. Check your connection and try again.',
    ]);
  });

  it('falls back to the Axios error message when the body has neither shape', () => {
    const error = makeAxiosError(500, {});

    expect(extractErrorMessages(error)).toEqual(['Request failed']);
  });

  it('unwraps a plain Error', () => {
    expect(extractErrorMessages(new Error('boom'))).toEqual(['boom']);
  });

  it('falls back to a generic message for a non-Error throwable', () => {
    expect(extractErrorMessages('some string was thrown')).toEqual(['An unexpected error occurred.']);
  });
});
