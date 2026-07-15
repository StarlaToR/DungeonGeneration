using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Generation_Procedural
{
    public static class DelaunayAlgorithm
    {
        public static Vector2 Min;
        public static Vector2 Max;
        
        /// <summary>
        /// Get the super triangle based on the points
        /// </summary>
        public static Triangle GetSuperTriangle(List<Vertex> points, float paddingFactor = 1.2f)
        {
            if (points == null || points.Count < 3)
                return new Triangle(Vector2.zero, Vector2.zero, Vector2.zero);

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (Vertex p in points)
            {
                minX = Mathf.Min(minX, p.X);
                minY = Mathf.Min(minY, p.Y);
                maxX = Mathf.Max(maxX, p.X);
                maxY = Mathf.Max(maxY, p.Y);
            }

            Min = new Vector2(minX, minY);
            Max = new Vector2(maxX, maxY);
            
            // Center and size of bounding box
            Vector2 center = new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
            float width = maxX - minX;
            float height = maxY - minY;
            float diagonal = Mathf.Sqrt(width * width + height * height);

            float radius = diagonal * paddingFactor;

            // Compute a rotation angle based on diagonal direction
            float angle = Mathf.Atan2(height, width);

            // Create triangle points around the center
            float triHeight = radius * Mathf.Sqrt(3f) / 2f;

            Vector2 v0 = new Vector2(center.x - radius, center.y - triHeight / 2f);
            Vector2 v1 = new Vector2(center.x + radius, center.y - triHeight / 2f);
            Vector2 v2 = new Vector2(center.x, center.y + triHeight);

            // Rotate the triangle around its center by the diagonal’s angle
            v0 = RotatePoint(v0, center, angle);
            v1 = RotatePoint(v1, center, angle);
            v2 = RotatePoint(v2, center, angle);

            float safePadding = diagonal * 0.05f;
            Vector2 dir0 = (v0 - center).normalized;
            Vector2 dir1 = (v1 - center).normalized;
            Vector2 dir2 = (v2 - center).normalized;

            v0 += dir0 * safePadding;
            v1 += dir1 * safePadding;
            v2 += dir2 * safePadding;

            return new Triangle(v0, v1, v2);
        }
        
        private static Vector2 RotatePoint(Vector2 point, Vector2 pivot, float angle)
        {
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);
            Vector2 dir = point - pivot;
            float x = dir.x * cos - dir.y * sin;
            float y = dir.x * sin + dir.y * cos;
            return pivot + new Vector2(x, y);
        }
        
        /// <summary>
        /// Actual implementation of the algorithm
        /// </summary>
        public static List<Triangle> UseDelaunayAlgorithm(List<Vertex> points, Triangle superTriangle)
        {
            if (points == null) 
                return new List<Triangle>();

            // Start triangulation with the single super triangle
            List<Triangle> triangulation = new List<Triangle> { superTriangle };

            foreach (Vertex point in points)
            {
                // Find all triangles with circumcircle containing the point
                List<Triangle> badTriangles = FindBadTriangle(point, triangulation);
                List<Edge> polygon = FindHoleBoundaries(badTriangles);

                // Remove bad triangles and unlink them from vertices
                foreach (Triangle triangle in badTriangles)
                {
                    foreach (Vertex vertex in triangle.vertices)
                    {
                        vertex.AdjacentTriangles.Remove(triangle);
                    }
                }
                triangulation.RemoveAll(t => badTriangles.Contains(t));

                // Create new triangles from point to each boundary edge
                foreach (Edge edge in polygon)
                {
                    // skip if edge contains the inserting point (shouldn't happen since polygon built from badTriangles)
                    if (edge.pointA == point || edge.pointB == point) 
                        continue;

                    Triangle newTri = new Triangle(point, edge.pointA, edge.pointB);
                    triangulation.Add(newTri);
                }
            }

            // Remove any triangle that uses a vertex from the super triangle
            var superVerts = new HashSet<Vertex>(superTriangle.vertices);
            triangulation.RemoveAll(t => t.vertices.Any(v => superVerts.Contains(v)));

            return triangulation;
        }

        
        /// <summary>
        /// Used in the algorithm to check for triangle that doesn't fit in all necessities
        /// </summary>
        private static List<Triangle> FindBadTriangle(Vertex point, List<Triangle> triangles)
        {
            List<Triangle> badTriangles = triangles.Where(o => o.IsPointInsideCircumCircle(point)).ToList();
            return badTriangles;
        }
        
        /// <summary>
        /// Get the boundary polygon
        /// </summary>
        private static List<Edge> FindHoleBoundaries(List<Triangle> badTriangles)
        {
            List<Edge> edges = new List<Edge>();
            foreach (Triangle triangle in badTriangles)
            {
                edges.Add(new Edge(triangle.vertices[0], triangle.vertices[1]));
                edges.Add(new Edge(triangle.vertices[1], triangle.vertices[2]));
                edges.Add(new Edge(triangle.vertices[2], triangle.vertices[0]));
            }

            IEnumerable<Edge> boundaryEdges = edges.GroupBy(o => o)
                .Where(g => g.Count() == 1)
                .Select(g => g.First());

            return boundaryEdges.ToList();
        }
    }
}