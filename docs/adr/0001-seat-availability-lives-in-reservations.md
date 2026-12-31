# Seat availability lives in Reservations

A seat's availability and its reservation always change together, so both live in `Reservations`. `Shows` owns only what the organiser decides: the show, its performances and their layouts. Holding, confirming and cancelling a reservation therefore stay inside one module, and only publishing and cancelling a performance involve both.

## Considered Options

- **Seats in `Shows`, reservations in `Reservations`.** Seats seem to belong to the performance, but every hold, confirmation and cancellation would change both modules.
- **A single module.** Equally sound, and simpler: no copied data and no messages. Rejected because this project also aims to practise communication between modules, and publishing and cancelling a performance are natural cases for it.

## Consequences

`Reservations` keeps its own copy of each published performance's start and layout. That is safe because both are fixed at publishing. Making either editable would need a new message.
