# User Story: Property Tour Scheduling

## Description

**As a** leasing agent,
**I want to** schedule, view, reschedule and cancel property tours for prospects,
**so that** I never double-book a property and can see my day at a glance.

Each agent has their own account and manages only their own tours. Prospects can check which time slots are open without an account.

## Acceptance Criteria

1. An agent can sign up and log in. Only logged-in agents can manage tours.
2. Anyone can see the available time slots for a property on a given day.
3. An agent can schedule a tour by entering the property, the prospect's name and email, and a date and time.
4. Tours can only be scheduled in the future and during business hours (9:00 AM to 6:00 PM).
5. A property cannot have two tours in the same hour.
6. An agent sees only their own tours, ordered by date, and can filter them by status.
7. An agent can reschedule or edit a scheduled tour, and the same scheduling rules apply.
8. An agent can mark a tour as Completed or Cancelled. Completed and cancelled tours can no longer be changed.
9. An agent can delete one of their tours after confirming.

## Implementation Details

- Two APIs: an Identity API (sign-up and login, issues a JWT) and a Tours API (CRUD, protected by JWT, with a public available-slots endpoint).
- Passwords are stored hashed. Another agent's tour returns 404.
- Demo data and demo credentials are seeded and listed in the README.
- Responsive Angular UI with no browser console errors or warnings.

## Story Points

**8**
