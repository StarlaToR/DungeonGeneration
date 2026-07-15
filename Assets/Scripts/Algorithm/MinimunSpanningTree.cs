using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Generation_Procedural
{
    public class MinimunSpanningTree
    {
        public bool showDelaunay = false;
        public bool showMST = false;
        
        private List<Vertex> _pointCoordinates = new List<Vertex>();
        private Triangle _triangle;
        private List<Triangle> triangles;
        private List<Edge> edges;

        public List<RoomTreeNode> GetMST(List<Cell> rooms, float percentAcceptEdges = 0.1f)
        {
            _pointCoordinates = new List<Vertex>();
            foreach (Cell point in rooms)
                _pointCoordinates.Add(new(point.position, point));

            _triangle = DelaunayAlgorithm.GetSuperTriangle(_pointCoordinates, 1.1f);
            triangles = DelaunayAlgorithm.UseDelaunayAlgorithm(_pointCoordinates, _triangle);

            Debug.Log($"Super Triangle:\nV0: {_triangle.vertices[0]}\nV1: {_triangle.vertices[1]}\nV2: {_triangle.vertices[2]}");

            edges = new List<Edge>();
            foreach (var triangle in triangles)
            {
                edges.Add(new Edge(triangle.vertices[0], triangle.vertices[1]));
                edges.Add(new Edge(triangle.vertices[1], triangle.vertices[2]));
                edges.Add(new Edge(triangle.vertices[2], triangle.vertices[0]));
            }

            if (showDelaunay)
                Draw(triangles, edges);

            int numberOfVertices = rooms.Count;
            List<Edge> minimunSpanningTree = new List<Edge>();
            edges = edges.OrderBy(edge => edge.weight).ToList();
            int[] parent = new int[numberOfVertices];
            for (int i = 0; i < numberOfVertices; i++)
                parent[i] = -1;
            int edgeCount = 0;
            int index = 0;
            while (edgeCount < numberOfVertices - 1)
            {
                Edge nextEdge = edges[index++];
                int x = FindParent(parent, rooms.FindIndex((h) => h == nextEdge.pointA.CellLinked));
                int y = FindParent(parent, rooms.FindIndex((h) => h == nextEdge.pointB.CellLinked));
                if (x != y)
                {
                    minimunSpanningTree.Add(nextEdge);
                    Union(parent, x, y);
                    edgeCount++;
                }
            }

            List<Edge> validatedEdges = new List<Edge>();
            foreach (Edge edge in edges)
            {
                if (minimunSpanningTree.Contains(edge))
                    validatedEdges.Add(edge);
                else if (Random.Range(0, 1f) <= percentAcceptEdges)
                    validatedEdges.Add(edge);
            }

            List<RoomTreeNode> roomTreeNodes = rooms.Select(t => new RoomTreeNode(t.id, t, new List<RoomTreeNode>())).ToList();
            foreach (Edge edge in validatedEdges)
            {
                RoomTreeNode R1 = roomTreeNodes.Find(r => r.id == edge.pointA.CellLinked.id);
                RoomTreeNode R2 = roomTreeNodes.Find(r => r.id == edge.pointB.CellLinked.id);

                if (!R1.linkedRooms.Contains(R2))
                    R1.linkedRooms.Add(R2);
                if (!R2.linkedRooms.Contains(R1))
                    R2.linkedRooms.Add(R1);
            }

            if (!showMST)
                return roomTreeNodes;

            foreach (RoomTreeNode r in roomTreeNodes)
            {
                foreach (RoomTreeNode room in r.linkedRooms)
                {
                    Debug.DrawLine(r.cell.position, room.cell.position, Color.red, 5000);
                }
            }

            return roomTreeNodes;
        }

        public void DrawDelaunay(float duration)
        {
            Draw(triangles, edges, duration);
        }
        
        public void DrawMST(List<RoomTreeNode> roomTreeNodes, float duration)
        {
            foreach (RoomTreeNode r in roomTreeNodes)
            {
                foreach (RoomTreeNode room in r.linkedRooms)
                {
                    Debug.DrawLine(new Vector3(r.cell.position.x, 0, r.cell.position.y),
                        new Vector3(room.cell.position.x, 0, room.cell.position.y), Color.cyan, duration);
                }
            }
        }
        
        private void Draw(List<Triangle> triangles, List<Edge> edges, float duration = 500)
        {
            if (_triangle == null || _triangle.vertices[0].Vec == new Vector2(-1, -1))
                return;

            Vector3 vertex0 = new Vector3(_triangle.vertices[0].Vec.x, 0, _triangle.vertices[0].Vec.y);
            Vector3 vertex1 = new Vector3(_triangle.vertices[1].Vec.x, 0, _triangle.vertices[1].Vec.y);
            Vector3 vertex2 = new Vector3(_triangle.vertices[2].Vec.x, 0, _triangle.vertices[2].Vec.y);
            Debug.DrawLine(vertex0, vertex1, Color.green, duration);
            Debug.DrawLine(vertex1, vertex2, Color.green, duration);
            Debug.DrawLine(vertex2, vertex0, Color.green, duration);

            foreach (var edge in edges)
            {
                vertex0 = new Vector3(edge.pointA.Vec.x, 0, edge.pointA.Vec.y);
                vertex1 = new Vector3(edge.pointB.Vec.x, 0, edge.pointB.Vec.y);
                Debug.DrawLine(vertex0, vertex1, Color.cyan, duration);
            }
        }
        
        static int FindParent(int[] parent, int vertex)
        {
            if (parent[vertex] == -1)
                return vertex;
            return FindParent(parent, parent[vertex]);
        }
        static void Union(int[] parent, int x, int y)
        {
            int xSet = FindParent(parent, x);
            int ySet = FindParent(parent, y);
            parent[xSet] = ySet;
        }
    }
}
