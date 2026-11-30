import { HttpErrorResponse } from '@angular/common/http';

/** RFC 9457 problem details as returned by both APIs. */
export interface ApiProblem {
  status?: number;
  title?: string;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}

/** Turns any HTTP failure into one readable sentence for the UI. */
export function describeError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }

  if (error.status === 0) {
    return 'Cannot reach the server. Check your connection and try again.';
  }

  const problem = (error.error ?? {}) as ApiProblem;
  if (problem.errors) {
    const first = Object.values(problem.errors).flat()[0];
    if (first) {
      return first;
    }
  }

  return problem.detail ?? problem.title ?? `Request failed (${error.status}).`;
}
