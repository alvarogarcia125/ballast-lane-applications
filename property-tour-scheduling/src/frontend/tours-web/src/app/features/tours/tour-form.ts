import { ChangeDetectionStrategy, Component, DestroyRef, inject, input, numberAttribute, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { merge } from 'rxjs';
import { describeError } from '../../core/api/api-error';
import { Property, Slot } from '../../core/api/property.model';
import { Tour, TourRequest } from '../../core/api/tour.model';
import { ToursApi } from '../../core/api/tours-api';
import { formatOfficeDate, formatOfficeTime, officeDate, officeTimeZone } from '../../core/util/office-time';
import { SlotPicker } from '../../shared/slot-picker';

/** Create (/tours/new) and edit (/tours/:id/edit). The route param binds to the id input. */
@Component({
  selector: 'app-tour-form',
  imports: [ReactiveFormsModule, RouterLink, SlotPicker],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tour-form.html',
  styleUrl: './tour-form.scss',
})
export class TourForm implements OnInit {
  readonly id = input(0, { transform: numberAttribute });

  private readonly api = inject(ToursApi);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly zone = officeTimeZone;
  protected readonly today = officeDate();
  protected readonly formatDate = formatOfficeDate;
  protected readonly formatTime = formatOfficeTime;
  protected readonly properties = signal<Property[]>([]);
  protected readonly slots = signal<Slot[]>([]);
  protected readonly slotsLoading = signal(false);
  protected readonly originalSlot = signal<string | null>(null);
  protected readonly saving = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = inject(NonNullableFormBuilder).group({
    propertyId: [0, Validators.min(1)],
    date: [officeDate(), Validators.required],
    scheduledAt: ['', Validators.required],
    prospectName: ['', [Validators.required, Validators.maxLength(150)]],
    prospectEmail: ['', [Validators.required, Validators.email]],
    prospectPhone: [''],
    notes: [''],
  });

  ngOnInit(): void {
    this.api.properties().subscribe({
      next: (list) => this.properties.set(list),
      error: (e: unknown) => this.error.set(describeError(e)),
    });

    const { propertyId, date } = this.form.controls;
    merge(propertyId.valueChanges, date.valueChanges)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.loadSlots(true));

    if (this.id()) {
      this.api.get(this.id()).subscribe({
        next: (tour) => this.fill(tour),
        error: (e: unknown) => this.error.set(describeError(e)),
      });
    }
  }

  pick(startsAt: string): void {
    this.form.controls.scheduledAt.setValue(startsAt);
    this.form.controls.scheduledAt.markAsTouched();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    const request: TourRequest = {
      propertyId: v.propertyId,
      prospectName: v.prospectName.trim(),
      prospectEmail: v.prospectEmail.trim(),
      prospectPhone: v.prospectPhone.trim() || null,
      scheduledAt: v.scheduledAt,
      notes: v.notes.trim() || null,
    };

    this.saving.set(true);
    this.error.set(null);
    const call = this.id() ? this.api.update(this.id(), request) : this.api.create(request);
    call.subscribe({
      next: () => void this.router.navigateByUrl('/tours'),
      error: (e: unknown) => {
        this.error.set(describeError(e));
        this.saving.set(false);
        this.loadSlots(false); // someone may have just taken the slot
      },
    });
  }

  private fill(tour: Tour): void {
    if (tour.isFinal) {
      this.error.set(`This tour is ${tour.status.toLowerCase()} and can no longer be changed.`);
      this.form.disable();
    }

    this.originalSlot.set(tour.scheduledAt);
    this.form.patchValue(
      {
        propertyId: tour.propertyId,
        date: officeDate(tour.scheduledAt),
        scheduledAt: tour.scheduledAt,
        prospectName: tour.prospectName,
        prospectEmail: tour.prospectEmail,
        prospectPhone: tour.prospectPhone ?? '',
        notes: tour.notes ?? '',
      },
      { emitEvent: false },
    );
    this.loadSlots(false);
  }

  private loadSlots(resetSelection: boolean): void {
    const { propertyId, date } = this.form.getRawValue();
    if (resetSelection) {
      this.form.controls.scheduledAt.setValue('');
    }
    if (!propertyId || !date) {
      this.slots.set([]);
      return;
    }

    this.slotsLoading.set(true);
    this.api.slots(propertyId, date).subscribe({
      next: (r) => {
        this.slots.set(r.slots);
        this.slotsLoading.set(false);
      },
      error: (e: unknown) => {
        this.error.set(describeError(e));
        this.slotsLoading.set(false);
      },
    });
  }
}
