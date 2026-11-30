import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, RouterStateSnapshot, UrlTree } from '@angular/router';
import { authGuard, guestGuard } from './auth.validation';
import { AuthService } from './auth.service';

describe('guards', () => {
  const auth = { isAuthenticated: vi.fn<() => boolean>() };
  const route = {} as ActivatedRouteSnapshot;
  const state = { url: '/tours/new' } as RouterStateSnapshot;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([]), { provide: AuthService, useValue: auth }] });
  });

  it('authGuard lets signed-in agents through', () => {
    auth.isAuthenticated.mockReturnValue(true);
    expect(TestBed.runInInjectionContext(() => authGuard(route, state))).toBe(true);
  });

  it('authGuard sends guests to /login with a return url', () => {
    auth.isAuthenticated.mockReturnValue(false);
    const result = TestBed.runInInjectionContext(() => authGuard(route, state)) as UrlTree;
    expect(result.toString()).toBe('/login?returnUrl=%2Ftours%2Fnew');
  });

  it('guestGuard sends signed-in agents to /tours', () => {
    auth.isAuthenticated.mockReturnValue(true);
    const result = TestBed.runInInjectionContext(() => guestGuard(route, state)) as UrlTree;
    expect(result.toString()).toBe('/tours');
  });
});
