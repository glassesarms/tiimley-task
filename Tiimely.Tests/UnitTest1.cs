using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tiimely.Api.Features.Threads;
using Xunit;

namespace Tiimely.Tests.Threads
{
    public class SimpleRunnerTests
    {
        private static (ThreadResult Result, List<ThreadEvent> Events) Run(IEnumerable<WorkItem> items)
        {
            var runner = new Runner();
            var spec = new RunSpec(items.ToList());
            var events = new List<ThreadEvent>();
            var res = runner.RunAsync(spec, new Progress<ThreadEvent>(e => events.Add(e)), CancellationToken.None)
                            .GetAwaiter().GetResult();

            events = events.OrderBy(e => e.TimestampUtc)
                           .ThenBy(e => e.Kind)
                           .ThenBy(e => e.ThreadId)
                           .ToList();

            return (res, events);
        }

        private static DateTimeOffset Started(IEnumerable<ThreadEvent> evts, string id) =>
            evts.First(e => e.ThreadId == id && e.Kind == "Starting").TimestampUtc;

        private static DateTimeOffset Completed(IEnumerable<ThreadEvent> evts, string id) =>
            evts.First(e => e.ThreadId == id && e.Kind == "Completed").TimestampUtc;

        private static double DurationSeconds(IEnumerable<ThreadEvent> evts, string id) =>
            (Completed(evts, id) - Started(evts, id)).TotalSeconds;

        private static void AssertApprox(double expected, double actual, double tol = 0.3) =>
            Assert.InRange(actual, expected - tol, expected + tol);

        [Fact]
        public void NoDependencies_TotalEqualsMax()
        {
            var items = new[]
            {
                new WorkItem("A", 1, null),
                new WorkItem("B", 2, null),
                new WorkItem("C", 1, null),
            };

            var (res, evts) = Run(items);

            AssertApprox(1, DurationSeconds(evts, "A"));
            AssertApprox(2, DurationSeconds(evts, "B"));
            AssertApprox(1, DurationSeconds(evts, "C"));

            AssertApprox(2, res.TotalSeconds);
        }

        [Fact]
        public void LinearDependency_ChildStartsAfterParent_TotalIsSum()
        {
            var items = new[]
            {
                new WorkItem("A", 1, null),
                new WorkItem("B", 2, "A"),
            };

            var (res, evts) = Run(items);

            Assert.True(Completed(evts, "A") <= Started(evts, "B"));

            AssertApprox(1, DurationSeconds(evts, "A"));
            AssertApprox(2, DurationSeconds(evts, "B"));

            AssertApprox(3, res.TotalSeconds);
        }
    }
}
