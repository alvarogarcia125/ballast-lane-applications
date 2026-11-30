export type TourStatus = 'Scheduled' | 'Completed' | 'Cancelled';

export const TOUR_STATUSES: readonly TourStatus[] = ['Scheduled', 'Completed', 'Cancelled'];

export interface Tour {
  id: number;
  propertyId: number;
  propertyName: string;
  propertyAddress: string;
  prospectId: number;
  prospectName: string;
  prospectEmail: string;
  prospectPhone: string | null;
  status: TourStatus;
  isFinal: boolean;
  /** ISO-8601 UTC. */
  scheduledAt: string;
  endsAt: string;
  notes: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface TourRequest {
  propertyId: number;
  prospectName: string;
  prospectEmail: string;
  prospectPhone: string | null;
  /** ISO-8601 with offset or Z. */
  scheduledAt: string;
  notes: string | null;
}
