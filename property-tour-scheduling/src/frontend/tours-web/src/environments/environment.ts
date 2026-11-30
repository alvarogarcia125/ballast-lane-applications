// Production: the SPA and both APIs are expected behind one host or reverse proxy
// (/api/auth/* -> Identity.Api, /api/* -> Tours.Api), so API calls are same-origin.
export const environment = {
  production: true,
  identityApiUrl: '',
  toursApiUrl: '',
  officeTimeZone: 'America/Bogota',
};
