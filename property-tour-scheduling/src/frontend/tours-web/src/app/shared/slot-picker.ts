import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Slot } from '../core/api/property.model';
import { formatOfficeTime } from '../core/util/office-time';

/** Grid of hourly slots. Read-only for the public view, selectable in the tour form. */
@Component({
  selector: 'app-slot-picker',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './slot-picker.html',
  styleUrl: './slot-picker.scss',
})
export class SlotPicker {
  readonly slots = input.required<Slot[]>();
  readonly selected = input<string | null>(null);
  readonly selectable = input(false);
  /** A slot held by the tour being edited counts as open. */
  readonly ownSlot = input<string | null>(null);
  readonly picked = output<string>();

  protected readonly view = computed(() =>
    this.slots().map((s) => ({
      startsAt: s.startsAt,
      label: formatOfficeTime(s.startsAt),
      open: s.isAvailable || sameInstant(s.startsAt, this.ownSlot()),
    })),
  );
}

export function sameInstant(a: string | null, b: string | null): boolean {
  return a !== null && b !== null && new Date(a).getTime() === new Date(b).getTime();
}
