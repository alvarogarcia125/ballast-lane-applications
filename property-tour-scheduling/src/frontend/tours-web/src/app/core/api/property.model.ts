export interface Property {
  id: number;
  name: string;
  address: string;
}

export interface Slot {
  startsAt: string;
  endsAt: string;
  isAvailable: boolean;
}

export interface PropertySlots {
  propertyId: number;
  /** yyyy-MM-dd in the office time zone. */
  date: string;
  timeZone: string;
  slots: Slot[];
}
