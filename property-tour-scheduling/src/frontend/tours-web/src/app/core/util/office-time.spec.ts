import { formatOfficeTime, officeDate } from './office-time';

describe('office time (America/Bogota, UTC-5)', () => {
  it('formats UTC instants in the office zone', () => {
    expect(formatOfficeTime('2030-01-08T15:00:00Z')).toBe('10:00 AM');
  });

  it('computes the office calendar date', () => {
    // 02:00 UTC on the 9th is still the 8th in Bogota.
    expect(officeDate('2030-01-09T02:00:00Z')).toBe('2030-01-08');
  });
});
