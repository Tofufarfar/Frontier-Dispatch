using System;
using System.Collections.Generic;
using NUnit.Framework;
using FrontierDispatch.Core;

namespace FrontierDispatch.Tests
{
    /// <summary>
    /// Small contract examples for later assignment phases.
    ///
    /// These are not an exhaustive assignment test suite.
    /// Students are expected to enable the relevant tests as they reach each
    /// phase and add meaningful tests of their own, including edge cases.
    /// </summary>
    public sealed class AssignmentStarterTests
    {
        // These tests document later assignment contracts without making the
        // untouched baseline red. Remove Ignore when you reach the named phase.

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
        }

        [Test]
        public void Dijkstra_StartEqualsGoal_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void Dijkstra_GoalDoesNotExist_ReturnsFalse()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 9999);
            Assert.That(result.Found, Is.False);
            Assert.That(result.TotalCost, Is.EqualTo(0));
        }
        
        [Test]
        public void Dijkstra_ReachesGoalAtLastNodeWithOptimalTraversal_ReturnsTrue()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 734);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(14));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 101,310,512,734 }));
        }
        
        [Test]
        public void Dijkstra_DeadEndDestination_ReturnsRoute()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 901);

            Assert.That(result.Found, Is.True);
            Assert.That(result.LocationIds[0], Is.EqualTo(101));
            Assert.That(result.LocationIds[^1], Is.EqualTo(901));
        }
        
        [Test]
        public void Dijkstra_OneWayConnectionToDeadEnd_ReturnsRoute()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 950);

            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(16));
            Assert.That(result.LocationIds, Is.EqualTo(new[] { 101, 310, 512, 734, 950 }));
        }

        [Test]
        public void Dijkstra_StartAtDeadEnd_ReturnsNotFound()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(950, 101);

            Assert.That(result.Found, Is.False);
            Assert.That(result.LocationIds, Is.Empty);
        }
        
        [Test]
        public void Reachability_DeadEndIsIncluded_AndCanBeStartedFrom()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());

            var fromHarbor = query.FindReachable(101, 1000);
            Assert.That(fromHarbor[950], Is.EqualTo(16));

            var fromDeadEnd = query.FindReachable(950, 1000);
            Assert.That(fromDeadEnd.Count, Is.EqualTo(1));
            Assert.That(fromDeadEnd[950], Is.EqualTo(0));
        }

        [Test]
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }
        
        [Test]
        public void Reachability_InvalidStart_ReturnsEmpty()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            Assert.That(query.FindReachable(12345, 10), Is.Empty);
        }

        [Test]
        public void Reachability_NegativeBudget_ReturnsEmpty()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            Assert.That(query.FindReachable(101, -1), Is.Empty);
        }

        [Test]
        public void Reachability_DeadEndLocation_IsIncludedWithoutCrashing()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, 1000);
            Assert.That(result.ContainsKey(901), Is.True);
        }

        [Test]
        public void Reachability_MaxTravelCost_LessThanOrEqualToTravelCost()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, 9);

            Assert.That(result.ContainsKey(901), Is.True);
            Assert.That(result, Is.Not.Empty);
        }
        
        [Test]
        public void Reachability_HasCorrectAmountOfElementsInList_ReturnsTrue()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(901, 8);

            Assert.That(result.ContainsKey(901), Is.True);
            Assert.That(result.Count.Equals(4));
        }
        
        [Test]
        public void Reachability_MaxTravelCost_LessThanTravelCost()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, 8);

            Assert.That(result.ContainsKey(901), Is.False);
            Assert.That(result, Is.Not.Empty);
        }
        
    }
}
