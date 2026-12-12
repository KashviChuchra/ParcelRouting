using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParcelRoutingandUndo
{
    internal class RoutingSystem
    {
        private readonly Dictionary<string, List<string>> _routes = new(StringComparer.OrdinalIgnoreCase);
        // centre = key, list = centres it can reach directly.
        // a-> b , a-> c
        // a-> b,c
        // b-> d

        private readonly Dictionary<string, string> _centreNames = new(StringComparer.OrdinalIgnoreCase);
        // check centre HUB1 -> hub1

        private sealed record RouteCommand(string Origin, string Destination);  // commands - lifo
 
        private readonly Stack<RouteCommand> _routeHistory = new();


        public string AddCentre(string name)
        {
            if (_routes.ContainsKey(name))
            {
                return $"Distribution centre {name} already exists. Duplicate centre rejected.";
            }

            _routes.Add(name, new List<string>());
            _centreNames.Add(name, name);

            return $"Distribution centre {name} added successfully.";
        }
        public string AddRoute(string origin, string destination)
        {
            // no selfloop
            if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
            {
                return "Invalid route: Origin and destination cannot be the same centre.";
            }

            if (!_routes.ContainsKey(origin))
            {
                return $"Invalid route: Origin centre '{origin}' does not exist.";
            }

            if (!_routes.ContainsKey(destination))
            {
                return $"Invalid route: Destination centre '{destination}' does not exist.";
            }

            string savedOrigin = _centreNames[origin];
            string savedDestination = _centreNames[destination];
            List<string> outgoingRoutes = _routes[savedOrigin];

            // check duplicate directed route
            // check if a origin has already dest
            if (outgoingRoutes.Contains(savedDestination, StringComparer.OrdinalIgnoreCase))
            {
                return $"Route {origin} -> {destination} already exists. Duplicate route rejected.";
            }

            outgoingRoutes.Add(savedDestination);
            // save in stack for history
            _routeHistory.Push(new RouteCommand(savedOrigin, savedDestination));

            return $"Route {origin} -> {destination} added successfully.";

        }
        public IReadOnlyList<string> FindRoute(string origin, string destination)
        {
            if (!_routes.ContainsKey(origin))
            {
                return [$"Invalid route query: Origin centre '{origin}' does not exist."];
            }

            if (!_routes.ContainsKey(destination))
            {
                return [$"Invalid route query: Destination centre '{destination}' does not exist."];
            }

            string savedOrigin = _centreNames[origin];
            string savedDestination = _centreNames[destination];

            if (string.Equals(savedOrigin,savedDestination,StringComparison.OrdinalIgnoreCase))
            {
                return ["Route Found:", savedOrigin, "Total Connections: 0"];
            }

            var queue = new Queue<string>(); // cuurent
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase); // centres already visited 
            var predecessor = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // which centre led to each newly reached centre c->b

            queue.Enqueue(savedOrigin);
            visited.Add(savedOrigin);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                foreach (string next in _routes[current])
                {
                    // checks b = visited or not, b not enter
                    if (!visited.Add(next))
                    {
                        continue;
                    }

                    // b<-a , d<-b, 
                    predecessor[next] = current;

                    // if b path is dest found
                    if (string.Equals(next,savedDestination,StringComparison.OrdinalIgnoreCase))
                    {
                        List<string> path = ReconstructPath(savedOrigin,savedDestination,predecessor);

                        return
                        [
                            "Shortest Route Found:",string.Join(" -> ", path), $"Total Connections: {path.Count - 1}"
                        ];
                    }

                    queue.Enqueue(next);
                }
            }

            return [$"No route found between {origin} and {destination}."];
        }

        private static List<string> ReconstructPath(string origin,string destination,Dictionary<string, string> predecessor)
        {
            // path = {E, D, B, A}
            // current {E, D, B, }
            var path = new List<string> { destination };
            string current = destination;

            while (!string.Equals(current, origin, StringComparison.OrdinalIgnoreCase))
            {
                current = predecessor[current];
                path.Add(current);
            }

            path.Reverse();
            return path;
        }

        // removes recently added successful route from the graph.
        public string Undo()
        {
            if (!_routeHistory.TryPop(out RouteCommand? lastRoute))
            {
                return "No route additions to undo.";
            }

            _routes[lastRoute.Origin].Remove(lastRoute.Destination); // B removed from A outging list

            return $"Last route addition {lastRoute.Origin} -> {lastRoute.Destination} has been undone successfully.";
        }
    }
}
