using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class TraversalTests
{
    private static (DependencyGraph, Node) DiamondGraph()
    {
        var g = new DependencyGraph();
        g.DependOn("A", "B");
        g.DependOn("A", "C");
        g.DependOn("B", "D");
        g.DependOn("C", "D");
        return (g, g.Add("A"));
    }

    private static string[] Names(IEnumerable<Node> nodes) => nodes.Select(node => node.Name).ToArray();

    private static string[] Drain(IEnumerator<Node> iterator)
    {
        var result = new List<string>();
        while (iterator.MoveNext())
            result.Add(iterator.Current.Name);
        return result.ToArray();
    }

    [TestMethod]
    public void Dfs()
    {
        var (g, a) = DiamondGraph();
        CollectionAssert.AreEqual(new[]{"A","B","D","C"}, Names(g.DepthFirst(a)));
    }

    [TestMethod]
    public void Bfs()
    {
        var (g, a) = DiamondGraph();
        CollectionAssert.AreEqual(new[]{"A","B","C","D"}, Names(g.BreadthFirst(a)));
    }

    [TestMethod]
    public void Diamond()
    {
        var (g, _) = DiamondGraph();
        Assert.AreEqual(0,g.FindCycle().Count);
    }

    [TestMethod]
    public void CyclePath()
    {
        var (g, _) = DiamondGraph();
        g.DependOn("D","A");
        CollectionAssert.AreEqual(new[]{"A","B","D","A"}, Names(g.FindCycle()));
    }

    [TestMethod]
    public void SelfLoop()
    {
        var (g, _) = DiamondGraph();
        g.DependOn("X","X");
        CollectionAssert.AreEqual(new[]{"X","X"}, Names(g.FindCycle()));
    }

    [TestMethod]
    public void Empty()
    {
        Assert.AreEqual(0,new DependencyGraph().DepthFirst(null).Count());
        Assert.AreEqual(0,new DependencyGraph().FindCycle().Count);
    }

    [TestMethod]
    public void Single()
    {
        var (g, _) = DiamondGraph();
        Assert.AreEqual("X",g.BreadthFirst(g.Add("X")).Single().Name);
    }

    [TestMethod]
    public void DfsCycle()
    {
        var (g, a) = DiamondGraph();
        g.DependOn("D","A");
        Assert.AreEqual(4,g.DepthFirst(a).Count());
    }

    [TestMethod]
    public void BfsCycle()
    {
        var (g, a) = DiamondGraph();
        g.DependOn("D","A");
        Assert.AreEqual(4,g.BreadthFirst(a).Count());
    }

    [TestMethod]
    public void Nested()
    {
        var (g, a) = DiamondGraph();
        var hits = 0;
        foreach(var n in g.DepthFirst(a)) foreach(var _ in g.BreadthFirst(n)) hits++;
        Assert.AreEqual(9,hits);
    }

    [TestMethod]
    public void Independent()
    {
        var (g, a) = DiamondGraph();
        using var first=g.Manual(a,false);
        using var second=g.Manual(a,false);
        first.MoveNext();
        first.MoveNext();
        second.MoveNext();
        Assert.AreEqual("A",second.Current.Name);
        Assert.AreEqual("B",first.Current.Name);
    }

    [TestMethod]
    public void Repeat()
    {
        var (g, a) = DiamondGraph();
        var sequence=g.DepthFirst(a);
        CollectionAssert.AreEqual(Names(sequence),Names(sequence));
    }

    [TestMethod]
    public void ManualDfs()
    {
        var (g, a) = DiamondGraph();
        using var e=g.Manual(a,false);
        CollectionAssert.AreEqual(Names(g.DepthFirst(a)), Drain(e));
    }

    [TestMethod]
    public void ManualBfs()
    {
        var (g, a) = DiamondGraph();
        using var e=g.Manual(a,true);
        CollectionAssert.AreEqual(Names(g.BreadthFirst(a)), Drain(e));
    }

    [TestMethod]
    public void Reset()
    {
        var (g, a) = DiamondGraph();
        using var e=g.Manual(a,true);
        Drain(e);
        e.Reset();
        Assert.IsTrue(e.MoveNext());
        Assert.AreSame(a,e.Current);
    }
}
