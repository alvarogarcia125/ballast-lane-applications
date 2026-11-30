import { TestBed } from '@angular/core/testing';
import { Slot } from '../core/api/property.model';
import { SlotPicker } from './slot-picker';

const slots: Slot[] = [
  { startsAt: '2030-01-08T14:00:00Z', endsAt: '2030-01-08T15:00:00Z', isAvailable: true },
  { startsAt: '2030-01-08T15:00:00Z', endsAt: '2030-01-08T16:00:00Z', isAvailable: false },
];

describe('SlotPicker', () => {
  function render(inputs: Record<string, unknown>) {
    const fixture = TestBed.createComponent(SlotPicker);
    for (const [k, v] of Object.entries(inputs)) {
      fixture.componentRef.setInput(k, v);
    }
    fixture.detectChanges();
    const buttons = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
    return { fixture, buttons };
  }

  it('shows times in the office zone and marks taken slots', () => {
    const { buttons } = render({ slots, selectable: true });

    expect(buttons.map((b) => b.querySelector('.time')?.textContent)).toEqual(['9:00 AM', '10:00 AM']);
    expect(buttons.map((b) => b.querySelector('.state')?.textContent)).toEqual(['Open', 'Taken']);
    expect(buttons[1].disabled).toBe(true);
  });

  it('emits the picked slot', () => {
    const { fixture, buttons } = render({ slots, selectable: true });
    const picked: string[] = [];
    fixture.componentInstance.picked.subscribe((v) => picked.push(v));

    buttons[0].click();

    expect(picked).toEqual(['2030-01-08T14:00:00Z']);
  });

  it('treats the edited tour own slot as open', () => {
    const { buttons } = render({ slots, selectable: true, ownSlot: '2030-01-08T15:00:00.000Z' });
    expect(buttons[1].disabled).toBe(false);
  });

  it('is read-only when not selectable', () => {
    const { buttons } = render({ slots });
    expect(buttons.every((b) => b.disabled)).toBe(true);
  });
});
