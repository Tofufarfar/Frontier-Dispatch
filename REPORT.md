# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1. Initial analysis

### How are locations and connections represented in the baseline?

<blockquote>Both Locations and Connections are represented as unsorted arrays, however when data is fetched from the WorldData it is returned as
  a ReadOnlyList.</blockquote>

### Which operations appear frequent?
<blockquote>Linear search, which appear in both FindLocationByID and FindOutgoingConnections.</blockquote>

### Which operation(s) do you predict may scale poorly?

<blockquote>The linear search since it has an average time complexity of O(n) which will make it scale poorly as the data set increases.</blockquote>

### What will you investigate first?

<blockquote>I plan to investigate how the world data is stored and then decide how to improve the efficiency of data fetching.</blockquote>

## 2. Data representation

### Describe important changes/retained choices, operations affected, and time/memory trade-offs.

<blockquote>I've decided to replace both the FindLocationByID and FindOutgoingConnections with Dictionaries. Although the trade-off will be to use more memory, it is still manageable with the current data size. Time complexity changes from an average of O(n) to O(1).</blockquote>

## 3. Algorithms and adaptation

### Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.
<blockquote>Using the Min Heap together with Djikstra 

For the travel-budget query, we check if the travel cost</blockquote>

## 4. Complexity

| Operation | Your representation/algorithm | Complexity | Short explanation |
| --- | --- | --- | --- |
| Find location by ID | Dictionary | O(1) | |
| Get outgoing connections | Dictionary | O(1) | |
| Priority queue enqueue | Min Heap | O(log N) | |
| Priority queue dequeue-min | Min Heap | O(log N) | |
| Route finding | Dijkstra | O((V + E) log V) | |

## 5. Correctness and testing

### Important tests/edge cases and what they demonstrate.
<blockquote></blockquote>
## 6. Performance investigation

### Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why

| Phase | Baseline | Current |
| --- | --- | --- |
| Medium world preparation | 1,609 ms | 6,434 ms |
| Repeated lookup/query workload | 680 ms  |  0,655 ms  |
| Allocated bytes | 1 093 072  | 1 509 136  |
| Priority queue dequeue-min |  N/A  |  4,956 ms    |

<blockquote>Explained:</blockquote>


## 7. Development reflection

### Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.
<blockquote></blockquote>
## 8. Tools and AI assistance
<blockquote>I used a little bit of AI assistance for clarification purposes (no code generated),
as well as for building the table in 'Program.cs' to make the result more readable.</blockquote>

## 9. VG extension

### Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A* comparison.
