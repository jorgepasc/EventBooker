# Module messages share the transaction

`Shows` announces that a performance was published or cancelled, and `Reservations` reacts inside the same database transaction. Either both modules' changes are saved or neither is, so nobody can get a reservation for a performance that is already cancelled.

## Considered Options

- **An outbox with later delivery.** The usual choice between modules, and it keeps them independent. Rejected because it leaves a moment when a cancelled performance still accepts reservations, and it adds a worker and repeated messages to handle. It remains a possible later exercise.

## Consequences

- If `Reservations` fails while reacting, the performance is not published or cancelled, and the organiser has to retry.
- Both modules must stay in the same database, and their changes must share one connection and transaction.
- Splitting a module into its own service would require replacing this with an outbox.
