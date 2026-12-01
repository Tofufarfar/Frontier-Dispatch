using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    public sealed class DijkstraRouteFinder
    {
        private readonly WorldQueries _worldQuery;
        
        public DijkstraRouteFinder(WorldData? world)
        {
            if (world == null)
            { 
                throw new ArgumentNullException(nameof(world));
            }
            _worldQuery = new WorldQueries(world);
        }
        
        public RouteResult FindRoute(int startLocationId, int goalLocationId)
        {
            
            if (_worldQuery == null)
            {
                throw new ArgumentNullException(nameof(_worldQuery));
            }

            if (_worldQuery.FindLocationById(startLocationId) == null || _worldQuery.FindLocationById(goalLocationId) == null)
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
                
                foreach (Connection edge in _worldQuery.FindOutgoingConnections(currentNode.Item))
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
            
            return RouteResult.NotFound(expandedNodes);
            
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
            
        }
    }
}
