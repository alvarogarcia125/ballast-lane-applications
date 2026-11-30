import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TourStatus } from '../core/api/tour.model';

@Component({
  selector: 'app-status-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './status-badge.html',
  styleUrl: './status-badge.scss',
})
export class StatusBadge {
  readonly status = input.required<TourStatus>();
}
