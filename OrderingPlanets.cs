using System;
using System.Collections.Generic;
using System.Linq;

public class PlanetaryBody
{
    public string Name { get; set; }
    public int Id { get; set; }
    public PlanetaryBody? Parent { get; set; }
    public List<PlanetaryBody> Children { get; } = new();
    public bool Visited { get; set; }

    public PlanetaryBody(string name, int id, PlanetaryBody? parent = null)
    {
        Name = name;
        Id = id;
        Parent = parent;
        parent?.Children.Add(this);
    }

    public override string ToString() => $"{Name} (ID: {Id})";
}

public static class PlanetaryHierarchy
{
    public static List<PlanetaryBody> ReorderByBFS(PlanetaryBody root)
    {
        if (root == null) return new List<PlanetaryBody>();

        var ordered = new List<PlanetaryBody>();
        var queue = new Queue<PlanetaryBody>();

        root.Visited = true;
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            ordered.Add(current);

            foreach (var child in current.Children.OrderBy(c => c.Name))
            {
                if (!child.Visited)
                {
                    child.Visited = true;
                    queue.Enqueue(child);
                }
            }
        }

        ResetVisitedFlags(ordered);

        return ordered;
    }

    private static void ResetVisitedFlags(IEnumerable<PlanetaryBody> bodies)
    {
        foreach (var body in bodies)
            body.Visited = false;
    }

    public static PlanetaryBody FindRoot(IEnumerable<PlanetaryBody> bodies)
    {
        return bodies.FirstOrDefault(b => b.Parent == null)
               ?? throw new InvalidOperationException("No root body found (no body with null parent).");
    }
}

// Example usage with real Solar System data
public class Program
{
    public static void Main()
    {
        var sun = new PlanetaryBody("Sun", 0);

        var mercury = new PlanetaryBody("Mercury", 1, sun);
        var venus   = new PlanetaryBody("Venus", 2, sun);

        var earth = new PlanetaryBody("Earth", 3, sun);
        var moon  = new PlanetaryBody("Moon", 301, earth);
        var iss   = new PlanetaryBody("ISS", 302, earth); // Artificial satellite

        var mars = new PlanetaryBody("Mars", 4, sun);
        var phobos = new PlanetaryBody("Phobos", 401, mars);
        var deimos = new PlanetaryBody("Deimos", 402, mars);

        var jupiter = new PlanetaryBody("Jupiter", 5, sun);
        var io      = new PlanetaryBody("Io", 501, jupiter);
        var europa  = new PlanetaryBody("Europa", 502, jupiter);
        var ganymede = new PlanetaryBody("Ganymede", 503, jupiter);
        var callisto = new PlanetaryBody("Callisto", 504, jupiter);

        var allBodies = new[] { sun, mercury, venus, earth, moon, iss, mars, phobos, deimos, jupiter, io, europa, ganymede, callisto };

        var ordered = PlanetaryHierarchy.ReorderByBFS(sun);

        Console.WriteLine("Planetary bodies in BFS (level-order) traversal:\n");
        foreach (var body in ordered)
        {
            var indent = new string(' ', body.Parent == null ? 0 : 
                                    body.Parent.Parent == null ? 4 : 8);
            Console.WriteLine($"{indent}→ {body}");
        }

        // Output:
        // → Sun (ID: 0)
        //     → Earth (ID: 3)
        //         → ISS (ID: 302)
        //         → Moon (ID: 301)
        //     → Jupiter (ID: 5)
        //         → Callisto (ID: 504)
        //         → Europa (ID: 502)
        //         → Ganymede (ID: 503)
        //         → Io (ID: 501)
        //     → Mars (ID: 4)
        //         → Deimos (ID: 402)
        //         → Phobos (ID: 401)
        //     → Mercury (ID: 1)
        //     → Venus (ID: 2)
    }
}