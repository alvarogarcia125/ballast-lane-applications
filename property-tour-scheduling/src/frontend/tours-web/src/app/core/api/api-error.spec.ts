import { HttpErrorResponse } from '@angular/common/http';
import { describeError } from './api-error';

describe('describeError', () => {
  it('uses the problem detail', () => {
    const e = new HttpErrorResponse({ status: 409, error: { detail: 'This property already has a tour at that time.' } });
    expect(describeError(e)).toBe('This property already has a tour at that time.');
  });

  it('uses the first validation message', () => {
    const e = new HttpErrorResponse({ status: 400, error: { title: 'Validation', errors: { ProspectEmail: ['The ProspectEmail field is required.'] } } });
    expect(describeError(e)).toBe('The ProspectEmail field is required.');
  });

  it('explains network failures', () => {
    expect(describeError(new HttpErrorResponse({ status: 0 }))).toContain('Cannot reach the server');
  });

  it('falls back for unknown errors', () => {
    expect(describeError(new Error('boom'))).toContain('Something went wrong');
  });
});
