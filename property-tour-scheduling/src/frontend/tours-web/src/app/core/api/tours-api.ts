import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Property, PropertySlots } from './property.model';
import { Tour, TourRequest, TourStatus } from './tour.model';

@Injectable({ providedIn: 'root' })
export class ToursApi {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.toursApiUrl}/api`;

  list(status?: TourStatus | null): Observable<Tour[]> {
    const params = status ? new HttpParams().set('status', status) : undefined;
    return this.http.get<Tour[]>(`${this.base}/tours`, { params });
  }

  get(id: number): Observable<Tour> {
    return this.http.get<Tour>(`${this.base}/tours/${id}`);
  }

  create(request: TourRequest): Observable<Tour> {
    return this.http.post<Tour>(`${this.base}/tours`, request);
  }

  update(id: number, request: TourRequest): Observable<Tour> {
    return this.http.put<Tour>(`${this.base}/tours/${id}`, request);
  }

  changeStatus(id: number, status: TourStatus): Observable<Tour> {
    return this.http.patch<Tour>(`${this.base}/tours/${id}/status`, { status });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/tours/${id}`);
  }

  properties(): Observable<Property[]> {
    return this.http.get<Property[]>(`${this.base}/properties`);
  }

  slots(propertyId: number, date: string): Observable<PropertySlots> {
    return this.http.get<PropertySlots>(`${this.base}/properties/${propertyId}/slots`, {
      params: new HttpParams().set('date', date),
    });
  }
}
