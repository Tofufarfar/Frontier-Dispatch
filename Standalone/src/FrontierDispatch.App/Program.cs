using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FrontierDispatch.Core;

RunBaseline();
static void RunBaseline()
{
    // Build the dataset before timing the repeated runtime queries.
    // This baseline therefore measures query work, not world construction.
    Stopwatch sw1 = Stopwatch.StartNew();
    long allocated = GC.GetAllocatedBytesForCurrentThread();
    long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
    WorldData world = WorldDatasetFactory.CreateMedium();
    WorldQueries queries = new(world);
    sw1.Stop();
    allocated = Math.Abs(allocated - GC.GetAllocatedBytesForCurrentThread());
    long allocatedAfter = GC.GetAllocatedBytesForCurrentThread();
    long allocatedDifference = Math.Abs(allocatedBefore-allocatedAfter);
    
    // The checksum provides a stable sanity check that the workload still
    // produces equivalent results after implementation changes.
    int checksum = 0;

    const int iterations = 5000;

    Stopwatch sw2 = Stopwatch.StartNew();

    for (int i = 0; i < iterations; ++i)
    {
        // Deterministically visit many different location IDs rather than
        // repeatedly querying the same location.
        int id = (i * 997) % world.Locations.Count;

        Location? location = queries.FindLocationById(id);
        checksum += location?.Id ?? 0;
        checksum += queries.FindOutgoingConnections(id).Count;

    }
    
    sw2.Stop();

    var rows = new (string Phase, string Metric, string Value)[]
    {
        ("Build world", "Allocated before (bytes)", $"{allocatedBefore:N0}"),
        ("Build world", "Allocated after (bytes)",  $"{allocatedAfter:N0}"),
        ("Build world", "Difference (bytes)",       $"{allocatedDifference:N0}"),
        ("Build world", "CreateMedium() load time", $"{sw1.Elapsed.TotalMilliseconds:F3} ms"),
        ("Dataset",     "Locations",                $"{world.Locations.Count:N0}"),
        ("Dataset",     "Connections",              $"{world.Connections.Count:N0}"),
        ("Query loop",  "Iterations",               $"{iterations:N0}"),
        ("Query loop",  "Elapsed",                  $"{sw2.Elapsed.TotalMilliseconds:F3} ms"),
        ("Query loop",  "Checksum",                 $"{checksum}"),
    };

    int w1 = Math.Max("Phase".Length,  rows.Max(r => r.Phase.Length));
    int w2 = Math.Max("Metric".Length, rows.Max(r => r.Metric.Length));
    int w3 = Math.Max("Value".Length,  rows.Max(r => r.Value.Length));

    string Border(char left, char mid, char right) =>
        $"{left}{new string('─', w1 + 2)}{mid}{new string('─', w2 + 2)}{mid}{new string('─', w3 + 2)}{right}";

    string Row(string a, string b, string c) =>
        $"│ {a.PadRight(w1)} │ {b.PadRight(w2)} │ {c.PadLeft(w3)} │";

    Console.WriteLine("Baseline world-query workload");
    Console.WriteLine();
    Console.WriteLine(Border('┌', '┬', '┐'));
    Console.WriteLine(Row("Phase", "Metric", "Value"));
    Console.WriteLine(Border('├', '┼', '┤'));

    for (int i = 0; i < rows.Length; i++)
    {
        // Draw a divider whenever the phase changes.
        if (i > 0 && rows[i].Phase != rows[i - 1].Phase)
            Console.WriteLine(Border('├', '┼', '┤'));

        Console.WriteLine(Row(rows[i].Phase, rows[i].Metric, rows[i].Value));
    }

    Console.WriteLine(Border('└', '┴', '┘'));
    Console.WriteLine(allocated);
    Console.WriteLine("Absolute time varies by machine. Keep this result for before/after comparison.");
}
