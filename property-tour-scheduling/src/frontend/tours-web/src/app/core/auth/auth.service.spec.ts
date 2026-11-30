import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { AuthResponse } from './auth.model';
import { AuthService } from './auth.service';

const response = (expiresInMs: number): AuthResponse => ({
  accessToken: 'jwt-token',
  expiresAt: new Date(Date.now() + expiresInMs).toISOString(),
  user: { id: 7, email: 'ana@x.com', fullName: 'Ana Agent' },
});

describe('AuthService', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('stores the session after login', () => {
    const auth = TestBed.inject(AuthService);

    auth.login('ana@x.com', 'Passw0rd!').subscribe();
    const req = http.expectOne(`${environment.identityApiUrl}/api/auth/login`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ email: 'ana@x.com', password: 'Passw0rd!' });
    req.flush(response(60_000));

    expect(auth.isAuthenticated()).toBe(true);
    expect(auth.token()).toBe('jwt-token');
    expect(auth.user()?.fullName).toBe('Ana Agent');
    expect(localStorage.getItem('tours.session')).toContain('jwt-token');
  });

  it('posts the registration and signs in', () => {
    const auth = TestBed.inject(AuthService);

    auth.register('Ana Agent', 'ana@x.com', 'Passw0rd!').subscribe();
    http.expectOne(`${environment.identityApiUrl}/api/auth/register`).flush(response(60_000));

    expect(auth.isAuthenticated()).toBe(true);
  });

  it('treats an expired stored token as signed out', () => {
    const expired = response(-1_000);
    localStorage.setItem('tours.session', JSON.stringify({ token: expired.accessToken, expiresAt: expired.expiresAt, user: expired.user }));

    const auth = TestBed.inject(AuthService);

    expect(auth.isAuthenticated()).toBe(false);
    expect(auth.token()).toBeNull();
  });

  it('logout clears the session and goes to /login', () => {
    const auth = TestBed.inject(AuthService);
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    auth.login('ana@x.com', 'x').subscribe();
    http.expectOne(() => true).flush(response(60_000));

    auth.logout();

    expect(auth.isAuthenticated()).toBe(false);
    expect(localStorage.getItem('tours.session')).toBeNull();
    expect(navigate).toHaveBeenCalledWith('/login');
  });
});
