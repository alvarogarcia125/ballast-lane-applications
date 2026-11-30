import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { Tour } from '../../core/api/tour.model';
import { ToursApi } from '../../core/api/tours-api';
import { TourList } from './tour-list';

const tour = (id: number, status: Tour['status']): Tour => ({
  id,
  propertyId: 1,
  propertyName: 'Riverside Lofts',
  propertyAddress: '120 River St',
  prospectId: 1,
  prospectName: 'Jamie Rivera',
  prospectEmail: 'jamie@example.com',
  prospectPhone: null,
  status,
  isFinal: status !== 'Scheduled',
  scheduledAt: '2030-01-08T15:00:00Z',
  endsAt: '2030-01-08T16:00:00Z',
  notes: null,
  createdAt: '2030-01-01T00:00:00Z',
  updatedAt: '2030-01-01T00:00:00Z',
});

describe('TourList', () => {
  const api = {
    list: vi.fn(),
    changeStatus: vi.fn(),
    delete: vi.fn(),
  };

  beforeEach(() => {
    api.list.mockReset().mockReturnValue(of([tour(1, 'Scheduled'), tour(2, 'Completed')]));
    api.changeStatus.mockReset().mockReturnValue(of(tour(1, 'Completed')));
    api.delete.mockReset().mockReturnValue(of(undefined));
    TestBed.configureTestingModule({
      imports: [TourList],
      providers: [provideRouter([]), { provide: ToursApi, useValue: api }],
    });
  });

  async function render() {
    const fixture = TestBed.createComponent(TourList);
    await fixture.whenStable();
    return { fixture, el: fixture.nativeElement as HTMLElement };
  }

  const button = (el: HTMLElement, label: string) =>
    Array.from(el.querySelectorAll('button')).filter((b) => b.textContent?.trim() === label);

  it('renders tours and only offers edits on scheduled ones', async () => {
    const { el } = await render();

    expect(el.querySelectorAll('li.tour').length).toBe(2);
    expect(button(el, 'Complete').length).toBe(1);
    expect(el.querySelectorAll('li.tour .danger').length).toBe(2);
    expect(el.textContent).toContain('10:00 AM');
  });

  it('filters by status', async () => {
    const { fixture, el } = await render();

    button(el, 'Cancelled')[0].click();
    await fixture.whenStable();

    expect(api.list).toHaveBeenLastCalledWith('Cancelled');
  });

  it('marks a tour completed and reloads', async () => {
    const { fixture, el } = await render();

    button(el, 'Complete')[0].click();
    await fixture.whenStable();

    expect(api.changeStatus).toHaveBeenCalledWith(1, 'Completed');
    expect(api.list).toHaveBeenCalledTimes(2);
  });

  it('asks for confirmation before deleting', async () => {
    const { fixture, el } = await render();

    button(el, 'Delete')[0].click();
    await fixture.whenStable();
    expect(api.delete).not.toHaveBeenCalled();
    expect(el.querySelector('dialog')?.hasAttribute('open')).toBe(true);

    Array.from(el.querySelectorAll('dialog button')).find((b) => b.textContent?.trim() === 'Delete')!.dispatchEvent(new Event('click'));
    await fixture.whenStable();

    expect(api.delete).toHaveBeenCalledWith(1);
  });
});
