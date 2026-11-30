import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { describeError } from '../../core/api/api-error';
import { TOUR_STATUSES, Tour, TourStatus } from '../../core/api/tour.model';
import { ToursApi } from '../../core/api/tours-api';
import { formatOfficeDate, formatOfficeTime, officeTimeZone } from '../../core/util/office-time';
import { ConfirmDialog } from '../../shared/confirm-dialog';
import { StatusBadge } from '../../shared/status-badge';

@Component({
  selector: 'app-tour-list',
  imports: [RouterLink, StatusBadge, ConfirmDialog],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tour-list.html',
  styleUrl: './tour-list.scss',
})
export class TourList {
  private readonly api = inject(ToursApi);

  protected readonly statuses = TOUR_STATUSES;
  protected readonly zone = officeTimeZone;
  protected readonly tours = signal<Tour[]>([]);
  protected readonly status = signal<TourStatus | null>(null);
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly busyId = signal<number | null>(null);
  protected readonly pendingDelete = signal<Tour | null>(null);

  protected readonly date = formatOfficeDate;
  protected readonly time = formatOfficeTime;

  constructor() {
    this.load();
  }

  protected deleteMessage(): string {
    const tour = this.pendingDelete();
    return tour ? `${tour.propertyName} with ${tour.prospectName} on ${this.date(tour.scheduledAt)} will be removed.` : '';
  }

  filter(status: TourStatus | null): void {
    this.status.set(status);
    this.load();
  }

  setStatus(tour: Tour, status: TourStatus): void {
    this.busyId.set(tour.id);
    this.api.changeStatus(tour.id, status).subscribe({
      next: () => this.load(),
      error: (e: unknown) => this.fail(e),
    });
  }

  confirmDelete(): void {
    const tour = this.pendingDelete();
    this.pendingDelete.set(null);
    if (!tour) {
      return;
    }

    this.busyId.set(tour.id);
    this.api.delete(tour.id).subscribe({
      next: () => this.load(),
      error: (e: unknown) => this.fail(e),
    });
  }

  private load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.api.list(this.status()).subscribe({
      next: (tours) => {
        this.tours.set(tours);
        this.loading.set(false);
        this.busyId.set(null);
      },
      error: (e: unknown) => {
        this.fail(e);
        this.loading.set(false);
      },
    });
  }

  private fail(e: unknown): void {
    this.error.set(describeError(e));
    this.busyId.set(null);
  }
}
