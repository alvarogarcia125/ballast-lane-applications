import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { describeError } from '../../core/api/api-error';
import { Property, Slot } from '../../core/api/property.model';
import { ToursApi } from '../../core/api/tours-api';
import { officeDate, officeTimeZone } from '../../core/util/office-time';
import { SlotPicker } from '../../shared/slot-picker';

/** Public page: anyone can check which hours are still open for a property. */
@Component({
  selector: 'app-availability',
  imports: [FormsModule, SlotPicker],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './availability.html',
  styleUrl: './availability.scss',
})
export class Availability implements OnInit {
  private readonly api = inject(ToursApi);

  protected readonly zone = officeTimeZone;
  protected readonly today = officeDate();
  protected readonly properties = signal<Property[]>([]);
  protected readonly propertyId = signal<number | null>(null);
  protected readonly date = signal(officeDate());
  protected readonly slots = signal<Slot[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  ngOnInit(): void {
    this.api.properties().subscribe({
      next: (list) => {
        this.properties.set(list);
        if (list.length > 0) {
          this.propertyId.set(list[0].id);
          this.load();
        }
      },
      error: (e: unknown) => this.error.set(describeError(e)),
    });
  }

  load(): void {
    const id = this.propertyId();
    if (!id || !this.date()) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.api.slots(id, this.date()).subscribe({
      next: (r) => {
        this.slots.set(r.slots);
        this.loading.set(false);
      },
      error: (e: unknown) => {
        this.error.set(describeError(e));
        this.loading.set(false);
      },
    });
  }
}
