import { environment } from '../../../environments/environment';

const zone = environment.officeTimeZone;

const dateFormat = new Intl.DateTimeFormat('en-US', {
  timeZone: zone,
  weekday: 'short',
  month: 'short',
  day: 'numeric',
  year: 'numeric',
});
const timeFormat = new Intl.DateTimeFormat('en-US', { timeZone: zone, hour: 'numeric', minute: '2-digit' });
const isoDateFormat = new Intl.DateTimeFormat('en-CA', { timeZone: zone, year: 'numeric', month: '2-digit', day: '2-digit' });

/** "Tue, Jan 8, 2030" in the office time zone. */
export function formatOfficeDate(iso: string): string {
  return dateFormat.format(new Date(iso));
}

/** "10:00 AM" in the office time zone. */
export function formatOfficeTime(iso: string): string {
  return timeFormat.format(new Date(iso));
}

/** yyyy-MM-dd of an instant, in the office time zone (what the slots endpoint expects). */
export function officeDate(instant: Date | string = new Date()): string {
  return isoDateFormat.format(typeof instant === 'string' ? new Date(instant) : instant);
}

export const officeTimeZone = zone;
