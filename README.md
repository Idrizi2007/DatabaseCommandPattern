This project is a simple implementation of the Command Pattern in C#, focused on demonstrating abstraction, composition, and polymorphism.

The goal is to model how database commands can be executed independently of the concrete database connection being used. A base DbConnection abstraction defines common behavior for database connections, while concrete implementations (e.g. SQL Server and Oracle) handle their own connection logic.

The DbCommand class represents a command that executes an instruction against a database without knowing how the connection is opened or closed, relying instead on polymorphism.

This project emphasizes:

Separation of concerns

Composition over inheritance

Safe object construction through validation

Polymorphic behavior at runtime

The implementation is intentionally simple and uses console output to simulate database interactions, making it easy to understand the underlying design principles without relying on external libraries or real databases.
