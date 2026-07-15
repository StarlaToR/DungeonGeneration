using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Generation_Procedural
{
    /// <summary>
    /// Purpose : Hold the informations about each room,
    /// Id (ref the room),
    /// Cell (ref the informations of the room)
    /// linkedRooms (hold the ref to the other rooms linked to this one through the delauway algo)
    /// </summary>
    public class RoomTreeNode
    {
        public int id;
        public Cell cell;
        public List<RoomTreeNode> linkedRooms;
        
        public RoomTreeNode(int _id, Cell _cell, List<RoomTreeNode> roomsLinked)
        {
            id = _id;
            cell = _cell;
            linkedRooms = roomsLinked;
        }
    }

    /// <summary>
    /// Purpose : Hold the informations of the links between points (rooms)
    /// Id (store the id of the edge to compare and get the more easily)
    /// PointA & PointB -> Position of the rooms linked by the edge
    /// </summary>
    public struct Edge : IEquatable<Edge>
    {
        public Guid id;
        public Vertex pointA;
        public Vertex pointB;

        public float weight { get; private set; }

        public Edge(Vertex _A, Vertex _B)
        {
            id = Guid.NewGuid();
            pointA = _A;
            pointB = _B;
            weight = Vector3.Distance(pointA.Vec, pointB.Vec);
        }

        public bool Equals(Edge other)
        {
            return (pointA == other.pointA && pointB == other.pointB) ||
                   (pointA == other.pointB && pointB == other.pointA);
        }

        public override bool Equals(object obj)
        {
            return obj is Edge e && Equals(e);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int ha = pointA?.GetHashCode() ?? 0;
                int hb = pointB?.GetHashCode() ?? 0;
                return ha ^ hb;
            }
        }

        public static bool operator ==(Edge left, Edge right) => left.Equals(right);
        public static bool operator !=(Edge left, Edge right) => !left.Equals(right);
    }

    /// <summary>
    /// Linear Equation functions, used in triangles
    /// </summary>
    public struct LinearEquation
    {
        public float pointA;
        public float pointB;
        public float pointC;

        public LinearEquation(Vector2 vecA, Vector2 vecB)
        {
            float deltaX = vecB.x - vecA.x;
            float deltaY = vecB.y - vecA.y;

            pointA = deltaY;
            pointB = -deltaX;
            pointC = pointA * vecA.x + pointB * vecA.y;
        }

        public LinearEquation PerpendicularLineAt(Vector2 pos)
        {
            LinearEquation perp = new LinearEquation
            {
                pointA = -pointB,
                pointB = pointA,
                pointC = (-pointB) * pos.x + pointA * pos.y
            };
            return perp;
        }

        public static Vector2 GetCrossingPoint(LinearEquation lineA, LinearEquation lineB)
        {
            float A1 = lineA.pointA, B1 = lineA.pointB, C1 = lineA.pointC;
            float A2 = lineB.pointA, B2 = lineB.pointB, C2 = lineB.pointC;

            float determinant = A1 * B2 - A2 * B1;
            if (Mathf.Abs(determinant) < Mathf.Epsilon)
                return Vector2.zero;

            float x = (C1 * B2 - C2 * B1) / determinant;
            float y = (A1 * C2 - A2 * C1) / determinant;

            return new Vector2(x, y);
        }
    }

    /// <summary>
    /// Triangle struct, hold the points 
    /// </summary>
    public class Triangle
    {
        public Vertex[] vertices;

        private Vector2 _circumCircle = new Vector2(float.NaN, float.NaN);
        private float _radiusSquared = float.NaN;

        public Vector2 CircumCircle
        {
            get
            {
                if (float.IsNaN(_circumCircle.x) || float.IsNaN(_circumCircle.y))
                {
                    _circumCircle = GetCircumCircle(this);

                    if (_circumCircle == Vector2.zero && ArePointsCollinear())
                    {
                        _circumCircle = new Vector2(1e6f, 1e6f);
                        _radiusSquared = 1e12f;
                    }
                    else
                    {
                        _radiusSquared = (_circumCircle.x - vertices[0].X) * (_circumCircle.x - vertices[0].X)
                                         + (_circumCircle.y - vertices[0].Y) * (_circumCircle.y - vertices[0].Y);
                    }
                }

                return _circumCircle;
            }
            private set { _circumCircle = value; }
        }

        private bool ArePointsCollinear()
        {
            Vector2 a = vertices[0].Vec;
            Vector2 b = vertices[1].Vec;
            Vector2 c = vertices[2].Vec;
            float area = a.x * (b.y - c.y) + b.x * (c.y - a.y) + c.x * (a.y - b.y);
            return Mathf.Approximately(area, 0f);
        }

        public bool IsPointInsideCircumCircle(Vertex point)
        {
            var cc = CircumCircle;
            float dx = point.X - cc.x;
            float dy = point.Y - cc.y;
            float squared = dx * dx + dy * dy;

            if (float.IsNaN(_radiusSquared))
            {
                _radiusSquared = (cc.x - vertices[0].X) * (cc.x - vertices[0].X)
                                 + (cc.y - vertices[0].Y) * (cc.y - vertices[0].Y);
            }

            return squared < _radiusSquared;
        }

        public Triangle(Vector2 pointA, Vector2 pointB, Vector2 pointC)
        {
            vertices = new Vertex[3] { new Vertex(pointA), new Vertex(pointB), new Vertex(pointC) };
            vertices[0].AdjacentTriangles.Add(this);
            vertices[1].AdjacentTriangles.Add(this);
            vertices[2].AdjacentTriangles.Add(this);
        }

        public Triangle(Vertex pointA, Vertex pointB, Vertex pointC)
        {
            vertices = new Vertex[3] { pointA, pointB, pointC };
            vertices[0].AdjacentTriangles.Add(this);
            vertices[1].AdjacentTriangles.Add(this);
            vertices[2].AdjacentTriangles.Add(this);
        }

        public static Vector2 GetCircumCircle(Triangle triangle)
        {
            LinearEquation lineAB = new LinearEquation(triangle.vertices[0].Vec, triangle.vertices[1].Vec);
            LinearEquation lineBC = new LinearEquation(triangle.vertices[1].Vec, triangle.vertices[2].Vec);

            Vector2 midAB = Vector2.Lerp(triangle.vertices[0].Vec, triangle.vertices[1].Vec, 0.5f);
            Vector2 midBC = Vector2.Lerp(triangle.vertices[1].Vec, triangle.vertices[2].Vec, 0.5f);

            LinearEquation perpendicularAB = lineAB.PerpendicularLineAt(midAB);
            LinearEquation perpendicularBC = lineBC.PerpendicularLineAt(midBC);

            Vector2 circumCircle = LinearEquation.GetCrossingPoint(perpendicularAB, perpendicularBC);

            if (circumCircle == Vector2.zero && triangle.ArePointsCollinear())
                return Vector2.zero;

            return circumCircle;
        }
    }

    public class Vertex : IEquatable<Vertex>
    {
        public float X { get; set; }
        public float Y { get; set; }
        public Vector2 Vec => new Vector2(X, Y);
        public Cell CellLinked = null;
        public List<Triangle> AdjacentTriangles { get; } = new List<Triangle>();

        public Vertex()
        {
        }

        public Vertex(Vector2 point)
        {
            X = point.x;
            Y = point.y;
        }
        public Vertex(Vector2 point, Cell linked)
        {
            X = point.x;
            Y = point.y;
            CellLinked = linked;
        }

        public bool Equals(Vertex other)
        {
            if (other is null) return false;
            return Mathf.Approximately(X, other.X) && Mathf.Approximately(Y, other.Y);
        }

        public override bool Equals(object obj) => Equals(obj as Vertex);

        public override int GetHashCode()
        {
            unchecked
            {
                int hx = X.GetHashCode();
                int hy = Y.GetHashCode();
                return (hx * 397) ^ hy;
            }
        }

        public static bool operator ==(Vertex a, Vertex b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Equals(b);
        }

        public static bool operator !=(Vertex a, Vertex b) => !(a == b);
    }

    public struct Segment
    {
        public Vector3 start;
        public Vector3 end;
        public bool horizontal;
        
        public Segment(Vector3 _start, Vector3 _end, bool _horizontal)
        {
            start = _start;
            end = _end;
            horizontal = _horizontal;
        }
    }
}