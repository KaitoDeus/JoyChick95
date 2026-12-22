using System;
using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    public struct PortalLink
    {
        public FloorZoneId fromZone;
        public FloorZoneId toZone;
        public Vector2 entryWorldPos;
        public Vector2 exitWorldPos;
    }

    /// <summary>
    /// Zero-dependency 2D orthogonal Grid A* pathfinder supporting concurrent multi-floor routing.
    /// Avoids external NavMeshPlus package conflicts on Unity 6000.5 WebGL builds.
    /// </summary>
    public class GridPathfinder2D
    {
        public readonly int Width;
        public readonly int Height;
        public readonly float CellSize;
        public readonly Vector2 Origin;

        private readonly bool[] _walkable;
        private readonly List<PortalLink> _portals = new();

        private static readonly Vector2Int[] Dirs =
        {
            new(0, 1), new(1, 0), new(0, -1), new(-1, 0)
        };

        public GridPathfinder2D(int width, int height, float cellSize = 1f, Vector2? origin = null)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
            Origin = origin ?? Vector2.zero;
            _walkable = new bool[width * height];
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public bool IsWalkable(int x, int y) => InBounds(x, y) && _walkable[y * Width + x];

        public void SetWalkable(int x, int y, bool value)
        {
            if (InBounds(x, y)) _walkable[y * Width + x] = value;
        }

        public void FillRect(int xMin, int yMin, int w, int h, bool value)
        {
            for (int y = yMin; y < yMin + h; y++)
                for (int x = xMin; x < xMin + w; x++)
                    SetWalkable(x, y, value);
        }

        public void RegisterPortal(FloorZoneId fromZone, FloorZoneId toZone, Vector2 entryWorld, Vector2 exitWorld)
        {
            _portals.Add(new PortalLink
            {
                fromZone = fromZone,
                toZone = toZone,
                entryWorldPos = entryWorld,
                exitWorldPos = exitWorld
            });
        }

        public Vector2Int WorldToCell(Vector2 worldPos)
        {
            int x = Mathf.FloorToInt((worldPos.x - Origin.x) / CellSize);
            int y = Mathf.FloorToInt((worldPos.y - Origin.y) / CellSize);
            return new Vector2Int(Mathf.Clamp(x, 0, Width - 1), Mathf.Clamp(y, 0, Height - 1));
        }

        public Vector2 CellToWorld(Vector2Int cell)
        {
            return new Vector2(Origin.x + (cell.x + 0.5f) * CellSize, Origin.y + (cell.y + 0.5f) * CellSize);
        }

        public Vector2Int FindNearestWalkable(Vector2Int center, int maxRadius = 4)
        {
            if (IsWalkable(center.x, center.y)) return center;
            for (int r = 1; r <= maxRadius; r++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (Mathf.Abs(dx) != r && Mathf.Abs(dy) != r) continue;
                        int nx = center.x + dx;
                        int ny = center.y + dy;
                        if (IsWalkable(nx, ny)) return new Vector2Int(nx, ny);
                    }
                }
            }
            return center;
        }

        /// <summary>Compute same-zone orthogonal A* path returning world waypoints.</summary>
        public List<Vector2> FindPath(Vector2 startWorld, Vector2 goalWorld)
        {
            Vector2Int start = FindNearestWalkable(WorldToCell(startWorld));
            Vector2Int goal = FindNearestWalkable(WorldToCell(goalWorld));
            var result = new List<Vector2>();

            if (!IsWalkable(start.x, start.y) || !IsWalkable(goal.x, goal.y))
                return result;
            if (start == goal)
            {
                result.Add(CellToWorld(goal));
                return result;
            }

            var open = new MinHeap();
            var cameFrom = new Dictionary<int, int>();
            var gScore = new Dictionary<int, int>();
            int startIdx = start.y * Width + start.x;
            int goalIdx = goal.y * Width + goal.x;

            gScore[startIdx] = 0;
            open.Push(startIdx, Heuristic(start, goal));
            var closed = new HashSet<int>();

            int iterations = 0;
            while (open.Count > 0 && iterations++ < 6000)
            {
                int current = open.Pop();
                if (current == goalIdx)
                {
                    Reconstruct(cameFrom, current, result);
                    return result;
                }
                if (!closed.Add(current)) continue;

                int cx = current % Width;
                int cy = current / Width;
                int curG = gScore[current];

                for (int i = 0; i < Dirs.Length; i++)
                {
                    int nx = cx + Dirs[i].x;
                    int ny = cy + Dirs[i].y;
                    if (!IsWalkable(nx, ny)) continue;

                    int nextIdx = ny * Width + nx;
                    if (closed.Contains(nextIdx)) continue;

                    int tentativeG = curG + 1;
                    if (!gScore.TryGetValue(nextIdx, out int existingG) || tentativeG < existingG)
                    {
                        cameFrom[nextIdx] = current;
                        gScore[nextIdx] = tentativeG;
                        int f = tentativeG + Heuristic(new Vector2Int(nx, ny), goal);
                        open.Push(nextIdx, f);
                    }
                }
            }
            return result;
        }

        /// <summary>Find cross-floor route chaining A* legs across registered FloorPortals when needed.</summary>
        public bool TryBuildRoute(FloorZoneId startZone, Vector2 startWorld, FloorZoneId goalZone, Vector2 goalWorld, out List<(FloorZoneId zone, Vector2 pos, bool isTeleport)> steps)
        {
            steps = new List<(FloorZoneId, Vector2, bool)>();
            if (startZone == goalZone)
            {
                var pts = FindPath(startWorld, goalWorld);
                foreach (var p in pts) steps.Add((startZone, p, false));
                return steps.Count > 0 || Vector2.Distance(startWorld, goalWorld) < 1f;
            }

            // BFS over Zone Portal graph (at most 5 zones -> trivial)
            var zoneQueue = new Queue<FloorZoneId>();
            var parentLink = new Dictionary<FloorZoneId, PortalLink>();
            var visited = new HashSet<FloorZoneId> { startZone };
            zoneQueue.Enqueue(startZone);
            bool found = false;

            while (zoneQueue.Count > 0)
            {
                var z = zoneQueue.Dequeue();
                if (z == goalZone) { found = true; break; }
                foreach (var link in _portals)
                {
                    if (link.fromZone == z && visited.Add(link.toZone))
                    {
                        parentLink[link.toZone] = link;
                        zoneQueue.Enqueue(link.toZone);
                    }
                }
            }
            if (!found) return false;

            var portalChain = new List<PortalLink>();
            var cur = goalZone;
            while (cur != startZone)
            {
                var pl = parentLink[cur];
                portalChain.Add(pl);
                cur = pl.fromZone;
            }
            portalChain.Reverse();

            Vector2 cursorPos = startWorld;
            FloorZoneId cursorZone = startZone;
            foreach (var pl in portalChain)
            {
                var leg = FindPath(cursorPos, pl.entryWorldPos);
                foreach (var p in leg) steps.Add((cursorZone, p, false));
                steps.Add((pl.toZone, pl.exitWorldPos, true));
                cursorZone = pl.toZone;
                cursorPos = pl.exitWorldPos;
            }

            var finalLeg = FindPath(cursorPos, goalWorld);
            foreach (var p in finalLeg) steps.Add((goalZone, p, false));
            return steps.Count > 0;
        }

        private static int Heuristic(Vector2Int a, Vector2Int b) => Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);

        private void Reconstruct(Dictionary<int, int> cameFrom, int current, List<Vector2> output)
        {
            var rev = new List<Vector2Int>();
            while (cameFrom.ContainsKey(current))
            {
                rev.Add(new Vector2Int(current % Width, current / Width));
                current = cameFrom[current];
            }
            rev.Reverse();
            foreach (var cell in rev) output.Add(CellToWorld(cell));
        }

        private sealed class MinHeap
        {
            private readonly List<(int node, int prio)> _heap = new();
            public int Count => _heap.Count;

            public void Push(int node, int prio)
            {
                _heap.Add((node, prio));
                int i = _heap.Count - 1;
                while (i > 0)
                {
                    int p = (i - 1) >> 1;
                    if (_heap[p].prio <= _heap[i].prio) break;
                    (_heap[p], _heap[i]) = (_heap[i], _heap[p]);
                    i = p;
                }
            }

            public int Pop()
            {
                int top = _heap[0].node;
                var last = _heap[_heap.Count - 1];
                _heap.RemoveAt(_heap.Count - 1);
                if (_heap.Count > 0)
                {
                    _heap[0] = last;
                    int i = 0;
                    int n = _heap.Count;
                    while (true)
                    {
                        int l = 2 * i + 1;
                        int r = 2 * i + 2;
                        int smallest = i;
                        if (l < n && _heap[l].prio < _heap[smallest].prio) smallest = l;
                        if (r < n && _heap[r].prio < _heap[smallest].prio) smallest = r;
                        if (smallest == i) break;
                        (_heap[i], _heap[smallest]) = (_heap[smallest], _heap[i]);
                        i = smallest;
                    }
                }
                return top;
            }
        }
    }
}
