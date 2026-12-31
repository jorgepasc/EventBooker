# ReservaPlazas

Attendees reserve numbered seats at scheduled performances of a show. This glossary fixes the words; the rules are in [docs/domain.md](./docs/domain.md).

## Shows

**Show**:
A work or activity that people can attend, described by its title and description. It is presented in one or more **Performances**.
_Avoid_: Event, activity, session

**Performance**:
One scheduled presentation of a **Show**, with its own start and **Layout**.
_Avoid_: Event, session, function, date

**Layout**:
The arrangement of a **Performance**'s places: a number of rows and a number of seats per row.
_Avoid_: Capacity, venue, room

## Reservations

**Allotment**:
The set of **Seats** that one published **Performance** offers for reservation.
_Avoid_: Availability, inventory, stock

**Seat**:
A single numbered place, such as B4, within one **Allotment**. B4 at two **Performances** is two different **Seats**.
_Avoid_: Place, spot, ticket

**Reservation**:
One **Attendee**'s claim on one or more **Seats** of a single **Allotment**.
_Avoid_: Booking, order, ticket

**Hold**:
A **Reservation** that has not been confirmed and lapses at its deadline.
_Avoid_: Lock, block, pre-reservation

**Attendee**:
The person who makes a **Reservation**, known only by an identifier.
_Avoid_: User, customer, client
