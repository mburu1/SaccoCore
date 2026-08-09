import { AxiosError } from 'axios';

interface ApiErrorBody {
  error?: string;
  errors?: string[];
}

/**
 * The Api's ExceptionHandlingMiddleware returns either `{ errors: string[] }` for validation
 * failures (400) or `{ error: string }` for not-found (404) / domain rule violations (422) /
 * unexpected failures (500). This normalizes both shapes into a flat list of messages.
 */
export function extractErrorMessages(error: unknown): string[] {
  if (error instanceof AxiosError) {
    const body = error.response?.data as ApiErrorBody | undefined;

    if (body?.errors?.length) {
      return body.errors;
    }

    if (body?.error) {
      return [body.error];
    }

    if (!error.response) {
      return ['Could not reach the server. Check your connection and try again.'];
    }

    return [error.message || 'An unexpected error occurred.'];
  }

  if (error instanceof Error) {
    return [error.message];
  }

  return ['An unexpected error occurred.'];
}
