import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { ToursApi } from './tours-api';

describe('ToursApi', () => {
  const base = `${environment.toursApiUrl}/api`;
  let api: ToursApi;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    api = TestBed.inject(ToursApi);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('lists tours with an optional status filter', () => {
    api.list('Completed').subscribe();
    expect(http.expectOne(`${base}/tours?status=Completed`).request.method).toBe('GET');

    api.list(null).subscribe();
    http.expectOne(`${base}/tours`);
  });

  it('changes status with PATCH', () => {
    api.changeStatus(5, 'Cancelled').subscribe();
    const req = http.expectOne(`${base}/tours/5/status`);
    expect(req.request.method).toBe('PATCH');
    expect(req.request.body).toEqual({ status: 'Cancelled' });
  });

  it('requests slots for a property and date', () => {
    api.slots(3, '2030-01-08').subscribe();
    http.expectOne(`${base}/properties/3/slots?date=2030-01-08`);
  });

  it('deletes a tour', () => {
    api.delete(9).subscribe();
    expect(http.expectOne(`${base}/tours/9`).request.method).toBe('DELETE');
  });
});
