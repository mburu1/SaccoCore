import { HttpErrorResponse } from '@angular/common/http';

/**
 * The Api's ExceptionHandlingMiddleware returns either `{ errors: string[] }` for validation
 * failures (400) or `{ error: string }` for not-found (404) / domain rule violations (422) /
 * unexpected failures (500). This normalizes both shapes into a flat list of messages.
 */
export function extractErrorMessages(error: unknown): string[] {
  if (error instanceof HttpErrorResponse) {
    const body = error.error;

    if (body && Array.isArray(body.errors)) {
      return body.errors as string[];
    }

    if (body && typeof body.error === 'string') {
      return [body.error];
    }

    if (error.status === 0) {
      return ['Could not reach the server. Check your connection and try again.'];
    }

    return [error.message || 'An unexpected error occurred.'];
  }

  if (error instanceof Error) {
    return [error.message];
  }

  return ['An unexpected error occurred.'];
}
