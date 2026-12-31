# Reservation rules receive only the locked data

Two rules look beyond a single reservation: a seat has at most one active reservation, and an attendee has at most 4 seats per performance. The code that holds seats receives the allotment's facts, the chosen seats with their current reservations, and that attendee's reservations in the performance. That is exactly the data protected by the locks, so attendees who choose different seats don't wait for each other.

## Considered Options

- **One object with the whole allotment**, its seats and all its reservations. The rules would be simpler to write and impossible to call with missing data. Rejected because saving it safely means locking all of it, so every attendee of a performance would wait in line.

## Consequences

The rules are only as correct as the data they receive. The caller must take the locks first, load the data afterwards, and leave nothing out. Unit tests can't prove that: it needs tests against Postgres.
