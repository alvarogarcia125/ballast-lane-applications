import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from './auth.service';

describe('authInterceptor', () => {
  let http: HttpClient;
  let controller: HttpTestingController;
  const auth = { token: vi.fn<() => string | null>(), logout: vi.fn() };

  beforeEach(() => {
    auth.token.mockReset();
    auth.logout.mockReset();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: auth },
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpClient);
    controller = TestBed.inject(HttpTestingController);
  });

  afterEach(() => controller.verify());

  it('adds the bearer token to API calls', () => {
    auth.token.mockReturnValue('abc');

    http.get(`${environment.toursApiUrl}/api/tours`).subscribe();

    expect(controller.expectOne(() => true).request.headers.get('Authorization')).toBe('Bearer abc');
  });

  it('does not leak the token to other hosts', () => {
    auth.token.mockReturnValue('abc');

    http.get('https://elsewhere.example.com/data').subscribe();

    expect(controller.expectOne(() => true).request.headers.has('Authorization')).toBe(false);
  });

  it('signs out when the API rejects the token', () => {
    auth.token.mockReturnValue('abc');

    http.get(`${environment.toursApiUrl}/api/tours`).subscribe({ error: () => undefined });
    controller.expectOne(() => true).flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.logout).toHaveBeenCalled();
  });

  it('does not sign out on a 401 from login (no token sent)', () => {
    auth.token.mockReturnValue(null);

    http.post(`${environment.identityApiUrl}/api/auth/login`, {}).subscribe({ error: () => undefined });
    controller.expectOne(() => true).flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(auth.logout).not.toHaveBeenCalled();
  });
});
