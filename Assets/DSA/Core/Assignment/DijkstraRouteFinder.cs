using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 4.

    /// <summary>
    /// Finds minimum-total-cost routes through a Frontier Dispatch world
    /// using Dijkstra's shortest-path algorithm.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// It should eventually use the student's prepared world representation
    /// and MinPriorityQueue implementation.
    /// </summary>
    public sealed class DijkstraRouteFinder
    {
        private readonly WorldData _world;

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        public DijkstraRouteFinder(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
        }

        /// <summary>
        /// Finds a minimum-total-travel-cost route from the start location
        /// to the goal location.
        ///
        /// A successful RouteResult should contain the route as location IDs,
        /// including both the start and goal locations.
        /// </summary>
        public RouteResult FindRoute(int startLocationId, int goalLocationId)
        {
            WorldData graph = _world;
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            if (graph.TryGetConnection(startLocationId) == null || graph.TryGetConnection(goalLocationId) == null)
            {
                return RouteResult.NotFound(0);
            }

            if (startLocationId == goalLocationId)
            {
                return RouteResult.Success(new[] { startLocationId }, 0, 0);
            }

            Dictionary<int, int> bestCost = new();
            Dictionary<int, int> cameFrom = new();
            MinPriorityQueue<int> frontier = new();

            bestCost[startLocationId] = 0;
            frontier.Enqueue(startLocationId, 0);

            int expandedNodes = 0;
            
            while (frontier.Count > 0)
            {
                MinPriorityQueue<int>.Entry currentNode = frontier.PeekEntry();
                frontier.Dequeue();

                if (currentNode.Priority > bestCost[currentNode.Item])
                {
                    continue;
                }
                
                expandedNodes++;
                
                if (currentNode.Item == goalLocationId)
                {
                    return RouteResult.Success(GetPath(), bestCost.GetValueOrDefault(goalLocationId), expandedNodes);
                }
                foreach (Connection edge in graph.TryGetConnection(currentNode.Item))
                {
                    int currentCost = bestCost[edge.FromLocationId] + edge.TravelCost;
                    if (!bestCost.ContainsKey(edge.ToLocationId) || bestCost[edge.ToLocationId] > currentCost)
                    {
                        bestCost[edge.ToLocationId] = currentCost;
                        cameFrom[edge.ToLocationId] = currentNode.Item;
                        frontier.Enqueue(edge.ToLocationId,currentCost);
                    }
                    
                }
                
            }

            IReadOnlyList<int> GetPath()
            {
                List<int> path = new();
                int current = goalLocationId;
                
                path.Add(current);
                
                while (current != startLocationId)
                {
                    current = cameFrom[current];
                    path.Add(current);
                }

                path.Reverse();
                
                return path;
            }
            
            return RouteResult.NotFound(expandedNodes);
        }
    }
}
