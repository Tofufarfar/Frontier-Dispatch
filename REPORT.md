# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis

### How are locations and connections represented in the baseline?

<blockquote>Both Locations and Connections are represented as unsorted arrays, however when data is fetched from the WorldData it is returned as
  a ReadOnlyList.</blockquote>

### Which operations appear frequent?
<blockquote>Linear search, which appear in both FindLocationByID and FindOutgoingConnections.</blockquote>

### Which operation(s) do you predict may scale poorly?

<blockquote>The linear search since it has an average time complexity of O(n) which will make it scale linearly as the data set increases.</blockquote>

### What will you investigate first?

<blockquote>I plan to investigate how the world data is stored and then decide how to improve the efficiency of data fetching.</blockquote>

## 2. Data representation

### Describe important changes/retained choices, operations affected, and time/memory trade-offs.

<blockquote>I've decided to replace both the FindLocationByID and FindOutgoingConnections with Dictionaries.
Although the trade-off will be to use more memory, it is still manageable with the current data size.
Time complexity changes from an average of O(n) to O(1).</blockquote>

## 3. Algorithms and adaptation

### Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.
<blockquote>Using the Min Heap together with Dijkstra we continuously add vertices to the frontier as long as the goal is not found.
Upon reaching the goal, we then iterate through all elements in the frontier to make sure we get the best possible path. We then rebuild the path using the cameFrom Dictionary starting at the goal postion and working
our way back, then use the Reverse() method before returning so it actually starts at the starting position instead of the goal.
<br></br>
For the travel-budget query, for each step we check if the travel budget is less than the current item's cost before proceeding. As soon as this is false we return bestCost.
</blockquote>

## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | Dictionary | O(1) | The ID is hashed and used as a key, so the location is found directly without scanning the array. Average case, costs extra memory for the dictionary. |
| Get outgoing connections | Dictionary | O(1) | Connections are grouped per source location ID when the world is prepared, so one lookup returns the list of outgoing edges instead of filtering all connections.|
| Priority queue enqueue | Min Heap | O(log n) |The new item is added at the end and sifted up to at most the height of the heap |
| Priority queue dequeue-min | Min Heap | O(log n) |The root is removed, the last item moves to the root and sifts down |
| Route finding | Dijkstra | O((V + E) log V) | Each node is dequeued once and each edge may cause one enqueue|

## 5. Correctness and testing

### Important tests/edge cases and what they demonstrate.
| Test Case | Expected behaviour | Observation  | Result |
| --- | --- |---| --- |
| Dijkstra_StartEqualsGoal | Returns a route containing only the start, with cost 0 | Case is handled without exploring the graph  | Pass |
| Dijkstra_ReachesGoalAtLastNodeWithOptimalTraversal | Returns true, and the route has the lowest total cost | The optimal route is found even when the goal is the last node discovered	  |Pass |
| Dijkstra_GoalDoesNotExist | Returns false when goal does not exist | The search terminates when the goal is unreachable, without looping  | Pass |
| Reachability_MaxTravelCost_LessThanOrEqualToTravelCost | Every returned location has cost ≤ budget | A location costing exactly the budget is included  | Pass |
| Reachability_ZeroBudget | Result includes only the start, at cost 0       | Start should always be reachable at 0 cost | Pass|
| Reachability_MaxTravelCost_LessThanTravelCost  | Locations costing more than the budget are excluded    | Nothing over budget should pass  |Pass|
| Reachability_HasCorrectAmountOfElementsInList | Result count equals the expected number of locations | The query returns the correct amount of locations  |Pass|

## 6. Performance investigation

### Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why

| Phase | Baseline | Improved |
| --- | --- | --- |
| Medium world preparation | ~1,609 ms | ~6,434 ms |
| Repeated lookup/query workload | ~680 ms  |  ~0,655 ms  |
| Allocated bytes | 1 093 072  | 1 509 136  |
| Priority queue dequeue-min |  N/A  |  4,956 ms    |

<blockquote>
Explained:

Preparation is about ~4,8 ms slower and allocates about 38% more memory (+416 064 bytes), because the Dictionaries are now built when the world is prepared.

This trade-off is expected. We pay a one-time cost up front to make each lookup O(1) instead of a linear scan.

The repeated workload dropped from 680 ms to 0.655 ms, so the extra preparation cost is repaid ~1000 times over within one run of the workload.

All measurements use the supplied RunBaseline() workload on the medium world: 5000 iterations, each calling FindLocationById and FindOutgoingConnections.
</blockquote>


## 7. Development reflection

### Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.
<blockquote>I got really confused when was I re-building the path in Dijkstra's:

                {
                    current = cameFrom[current];
                    path.Add(current);
                }
I was missing the intuition that the cameFrom[current] is pointing at the Value and not the Key.

I tried to follow the loop on my own first, but I kept reading it as a lookup of `current` itself. I then discussed it with classmates, and walking through a small example together made it clear.
</blockquote>
## 8. Tools and AI assistance
<blockquote>I used a little bit of AI assistance for clarification purposes (no code generated). Also
used for building the table in 'Program.cs' to make the result more readable.</blockquote>

## 9. VG extension

### Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
