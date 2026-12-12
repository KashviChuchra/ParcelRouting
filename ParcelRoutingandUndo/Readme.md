An in-memory C# console application for managing distribution centres and one-way routes. It supports shortest-route lookup with breadth-first search (BFS), and undoing the latest successful route addition.

## Commands

Enter one command per line:

```text
ADD_CENTRE <Name>
ADD_ROUTE <Origin> <Destination>
FIND_ROUTE <Origin> <Destination>
UNDO
EXIT
```

Example:

```text
ADD_CENTRE A
ADD_CENTRE B
ADD_ROUTE A B
FIND_ROUTE A B
UNDO
EXIT
```

Centre names are case-insensitive. Adding `A -> B` creates a one-way route; it does not create `B -> A`. Duplicate centres, duplicate routes, self-loops, and routes or queries that reference missing centres are rejected with a message. Failed route additions are not recorded in undo history. `UNDO` removes the most recently added route, or reports safely when there are no successful route additions to undo.

## Shortest-route search

The graph is stored as an adjacency list: each centre maps to the list of centres it can reach directly. `FIND_ROUTE` uses BFS with a queue. BFS explores every centre one connection away before exploring centres two connections away. Since each route has equal cost, the first route BFS finds to the destination has the fewest connections. A depth-first search can follow a longer branch first and does not guarantee a shortest route.

A visited set ensures that each centre is explored at most once, so cycles cannot cause endless traversal. A predecessor dictionary records the centre that first reached each newly visited centre. To construct the answer, the program follows predecessor links backward from the destination to the origin, then reverses that list. The displayed route includes both endpoints; the number of connections is the number of centres in the path minus one. A query from a centre to itself has zero connections.

For `V` centres and `E` routes, BFS runs in **O(V + E)** time in the worst case and uses **O(V)** additional space for its queue, visited set, and predecessor data.

## Build and run

From the project directory, run:

```powershell
dotnet run
```

To package the source, remove generated `bin` and `obj` folders before creating the archive.
