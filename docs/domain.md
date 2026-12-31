# Domain

ReservaPlazas exists to practise concurrency: many attendees compete for the same seats. This document describes the agreed design, which is not built yet. The words are defined in [GLOSSARY.md](../GLOSSARY.md).

## Modules

| | Shows | Reservations |
|---|---|---|
| Owns | Shows, performances, layouts | Allotments, seats, reservations |
| Answers | What is on, and when? | Which seats are free, and who has them? |
| Changes when | The organiser edits | Attendees reserve |
| Contention | Low | High |

`Shows` is still called `Events` in the code.

```mermaid
flowchart LR
    Reservations --> Contracts[Shows.Contracts]
    Shows --> Contracts
```

- `Reservations` depends only on `Shows.Contracts`, which contains the messages. `Shows` does not know that `Reservations` exists.
- Both modules use the same Postgres database, each with its own schema. No query crosses schemas.

[ADR 0001](./adr/0001-seat-availability-lives-in-reservations.md) explains the boundary.

## Example

| Module | Data |
|---|---|
| Shows | Show 7, "Hamlet" |
| Shows | Performance 12 of show 7, 25th at 18:00, 10 rows of 10 seats, published |
| Reservations | Allotment for performance 12, starts on the 25th at 18:00, open |
| Reservations | Seats B4 and B5, taken by reservation 31. Seat B6, free |
| Reservations | Reservation 31, Ana, held until 17:10 |

A show has many performances. Each published performance has exactly one allotment.

## States

Performance:

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Published
    Published --> Cancelled
```

Reservation:

```mermaid
stateDiagram-v2
    [*] --> Held
    Held --> Confirmed
    Held --> Expired
    Held --> Cancelled
    Confirmed --> Cancelled
```

## Rules

### Performances

1. Start and layout are fixed when the performance is published. The show's title and description stay editable.
2. A performance can only be published if its start is in the future.
3. Only a published performance can be cancelled, and only before it starts. Cancelling is final and cancels all its active reservations.
4. A layout has 1 to 10 rows, named A to J, and 1 to 10 seats per row, numbered from 1.
5. Performances may overlap, because there are no venues.

### Reservations

A reservation is **active** when it is confirmed, or held and before its deadline.

1. A seat has at most one active reservation.
2. A reservation covers 1 to 4 seats chosen by the attendee, all or nothing.
3. An attendee has at most 4 seats in active reservations per performance.
4. A hold lasts 10 minutes by default.
5. The deadline ends a hold. Confirming after it fails, even if the seats are still free.
6. Only whole reservations can be cancelled, whether held or confirmed.
7. Holding, confirming and cancelling close when the performance starts.
8. Only the attendee who made a reservation can confirm or cancel it. This compares identifiers and is not real security.

## Messages

| Message | Carries | Reservations reacts by |
|---|---|---|
| `PerformancePublished` | Performance id, start, layout | Creating the allotment and its seats |
| `PerformanceCancelled` | Performance id | Closing the allotment and cancelling its active reservations |

The reaction runs in the sender's database transaction: both modules' changes are saved, or neither is. [ADR 0002](./adr/0002-module-messages-share-the-transaction.md) explains why.

## Concurrency

A hold and a database lock are different things. A hold is saved data that lasts minutes. A lock lasts only while a transaction saves. No transaction stays open while an attendee decides.

### Lock order

Holding, confirming and cancelling a reservation take their locks in this order:

1. **The allotment, shared.** Attendees don't block each other. Cancelling the performance takes it exclusively, so it never overlaps with a reservation being saved.
2. **The attendee within the performance.** Two simultaneous requests can't both pass the limit of 4.
3. **The seats, sorted.** Two attendees who want B4 and B5 always start with B4, so they can't deadlock.

Attendees who choose different seats don't wait for each other. The rules then check only the data those locks protect: see [ADR 0003](./adr/0003-reservation-rules-receive-only-the-locked-data.md).

### Expired holds

No job is needed to free seats. A seat is available when it has no active reservation, and that is decided by comparing the deadline with the current time:

1. Ana holds B4 until 17:10 and does not confirm.
2. At 17:11 her reservation is still saved as held, but it is no longer active.
3. Luis asks for B4. In one transaction, Ana's reservation is marked expired and B4 goes to Luis.

If nobody asks for B4, the reservation stays saved as held. Anything that reads it must treat it as expired.

If one request has to mark several reservations as expired, it does so in id order.

### Clock

Every time comparison uses the database clock, read after the locks are obtained. In Postgres that means `clock_timestamp()`: `now()` returns the time the transaction started, which may be before a deadline that passed while waiting.

### Races to test

| Race | Expected result |
|---|---|
| Two attendees want the same seat | One gets it, the other is refused |
| One wants B4 and B5, another B5 and B4 | One gets both, the other gets none, no deadlock |
| One attendee sends two requests for 3 seats | One succeeds, the other exceeds the limit |
| Ana confirms as her hold expires and Luis takes the seat | Exactly one of them has it |
| A hold is requested as the performance is cancelled | No active reservation remains |

## Out of scope

Possible later exercises: payments, a waiting list, notifications, an outbox, idempotency keys, cancelling a whole show at once, venues, and comparing other locking strategies.
