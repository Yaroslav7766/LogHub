using System.Collections;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub;

public sealed class Node(string name)
{
    internal List<Node> Dependencies { get; } = [];
    public string Name { get; } = name;
    public override string ToString() => Name;
}

public sealed class DependencyGraph
{
    private readonly Dictionary<string, Node> nodes = new(StringComparer.Ordinal);

    public Node Add(string name)
    {
        if (!nodes.TryGetValue(name, out var node))
            nodes.Add(name, node = new Node(name));
        return node;
    }

    public void DependOn(string service, string dependency) =>
        Add(service).Dependencies.Add(Add(dependency));

    public static DependencyGraph FromServices(IServiceCollection services)
    {
        var graph = new DependencyGraph();
        foreach (var registration in services)
        {
            var name = Label(registration.ServiceType);
            graph.Add(name);
            if (registration.ImplementationType is not { } implementation)
                continue;
            foreach (var parameter in implementation.GetConstructors().Single().GetParameters())
                graph.DependOn(name, Label(parameter.ParameterType));
        }
        return graph;
    }

    private static string Label(Type type) => type == typeof(IEnumerable<Record?>) ? "Записи в памяти" : type.Name;

    public IEnumerable<Node> DepthFirst(Node? root) => Walk(root, false);
    public IEnumerable<Node> BreadthFirst(Node? root) => Walk(root, true);

    public IEnumerator<Node> Manual(Node? root, bool breadthFirst) => new GraphEnumerator(root, breadthFirst);

    private static IEnumerable<Node> Walk(Node? root, bool breadthFirst)
    {
        var traversal = new Traversal(root, breadthFirst);
        while (traversal.Next() is { } node)
            yield return node;
    }

    public IReadOnlyList<Node> FindCycle()
    {
        var finished = new HashSet<Node>();
        var path = new List<Node>();
        var active = new Dictionary<Node, int>();
        foreach (var root in nodes.Values)
            if (Search(root) is { } cycle)
                return cycle;
        return [];

        Node[]? Search(Node node)
        {
            if (active.TryGetValue(node, out var start))
                return [.. path.Skip(start), node];
            if (finished.Contains(node))
                return null;
            active.Add(node, path.Count);
            path.Add(node);
            foreach (var dependency in node.Dependencies)
                if (Search(dependency) is { } cycle)
                    return cycle;
            path.RemoveAt(path.Count - 1);
            active.Remove(node);
            finished.Add(node);
            return null;
        }
    }
}

internal sealed class Traversal
{
    private readonly bool breadthFirst;
    private readonly LinkedList<Node> pending = [];
    private readonly HashSet<Node> visited = [];

    public Traversal(Node? root, bool breadthFirst)
    {
        this.breadthFirst = breadthFirst;
        if (root is not null)
            pending.AddLast(root);
    }

    public Node? Next()
    {
        while (pending.First is { } first)
        {
            pending.RemoveFirst();
            if (!visited.Add(first.Value))
                continue;
            var neighbors = first.Value.Dependencies;
            if (breadthFirst)
                foreach (var next in neighbors)
                    pending.AddLast(next);
            else
                for (var index = neighbors.Count - 1; index >= 0; index--)
                    pending.AddFirst(neighbors[index]);
            return first.Value;
        }
        return null;
    }
}

public sealed class GraphEnumerator(Node? root, bool breadthFirst) : IEnumerator<Node>
{
    private Traversal? traversal = new(root, breadthFirst);
    private Node? current;

    public Node Current => current ?? throw new InvalidOperationException("Итератор вне последовательности.");
    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        current = traversal?.Next();
        return current is not null;
    }

    public void Reset()
    {
        ObjectDisposedException.ThrowIf(traversal is null, this);
        traversal = new Traversal(root, breadthFirst);
        current = null;
    }

    public void Dispose()
    {
        traversal = null;
        current = null;
    }
}
