using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 5. Adapt shortest-path reasoning to a travel-cost budget.

    /// <summary>
    /// Finds locations that can be reached from a starting location without
    /// exceeding a maximum total travel cost.
    ///
    /// This is an adaptation of shortest-path reasoning: instead of searching
    /// for one goal, the query determines the cheapest known cost to every
    /// location that fits within the supplied budget.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    ///
    /// What do we mean by "query"? In this context, a query is simply a one-time search for information.
    /// </summary>
    public sealed class ReachabilityQuery
    {
        private readonly WorldQueries _worldQuery;

        public ReachabilityQuery(WorldData world)
        {
            if (world == null)
                throw new ArgumentNullException(nameof(world));
            _worldQuery = new WorldQueries(world);
        }

        public IReadOnlyDictionary<int, int> FindReachable(int startLocationId, int maxTravelCost)
        {
            Dictionary<int, int> bestCost = new();

            if (maxTravelCost < 0 || _worldQuery.FindLocationById(startLocationId) == null)
            {
                return bestCost;
            }

            MinPriorityQueue<int> frontier = new();

            bestCost[startLocationId] = 0;
            frontier.Enqueue(startLocationId, 0);

            while (frontier.Count > 0)
            {
                MinPriorityQueue<int>.Entry currentNode = frontier.PeekEntry();
                frontier.Dequeue();

                if (currentNode.Priority > bestCost[currentNode.Item])
                    continue;

                foreach (Connection edge in _worldQuery.FindOutgoingConnections(currentNode.Item))
                {
                    int newCost = bestCost[currentNode.Item] + edge.TravelCost;

                    if (newCost <= maxTravelCost &&
                        (!bestCost.TryGetValue(edge.ToLocationId, out int known) || newCost < known))
                    {
                        bestCost[edge.ToLocationId] = newCost;
                        frontier.Enqueue(edge.ToLocationId, newCost);
                    }
                }
            }

            return bestCost;
        }
    }
}
