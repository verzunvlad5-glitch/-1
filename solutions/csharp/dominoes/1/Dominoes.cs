using System.Collections.Generic;
using System.Linq;

public static class Dominoes
{
    public static bool CanChain(IEnumerable<(int, int)> dominoes) =>
        BuildChain(dominoes) != null;

    // Повертає ланцюг або null, якщо скласти його неможливо
    public static List<(int, int)>? BuildChain(IEnumerable<(int, int)> dominoes)
    {
        var tiles = dominoes.ToList();
        if (tiles.Count == 0)
            return new List<(int, int)>();

        // Для кожного числа зберігаємо індекси кісточок, на яких воно є
        var graph = new Dictionary<int, Stack<int>>();

        void AddEdge(int number, int index)
        {
            if (!graph.TryGetValue(number, out var edges))
                graph[number] = edges = new Stack<int>();
            edges.Push(index);
        }

        for (int i = 0; i < tiles.Count; i++)
        {
            AddEdge(tiles[i].Item1, i);
            AddEdge(tiles[i].Item2, i);
        }

        // Кожне число має траплятися парну кількість разів
        if (graph.Values.Any(edges => edges.Count % 2 != 0))
            return null;

        // Алгоритм Гірхольцера
        var used = new bool[tiles.Count];
        var path = new Stack<int>();
        var circuit = new List<int>();
        path.Push(tiles[0].Item1);

        while (path.Count > 0)
        {
            int current = path.Peek();
            var edges = graph[current];

            while (edges.Count > 0 && used[edges.Peek()])
                edges.Pop();

            if (edges.Count == 0)
            {
                circuit.Add(path.Pop());
                continue;
            }

            int index = edges.Pop();
            used[index] = true;

            var (a, b) = tiles[index];
            path.Push(current == a ? b : a);
        }

        // Якщо використано не всі кісточки, граф незв'язний
        if (used.Any(u => !u))
            return null;

        return circuit.Zip(circuit.Skip(1), (left, right) => (left, right)).ToList();
    }
}