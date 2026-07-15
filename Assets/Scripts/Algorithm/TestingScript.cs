using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Generation_Procedural
{
    public class TestingScript : MonoBehaviour
    {
        [SerializeField] private Canvas _canvas;
        [SerializeField] private List<RectTransform> _points = new List<RectTransform>();
        [SerializeField] private Button _button;
        [SerializeField] private float _padding = 100f;
        
        private List<Vertex> _pointCoordinates = new List<Vertex>();
        private Triangle _triangle;
        
        private void Start()
        {
            _button.onClick.AddListener(CalculateTriangle);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(CalculateTriangle);
        }

        void CalculateTriangle()
        {
            foreach (RectTransform point in _points)
                _pointCoordinates.Add(new (point.position));

            _triangle = DelaunayAlgorithm.GetSuperTriangle(_pointCoordinates, _padding);
            List<Triangle> triangles = DelaunayAlgorithm.UseDelaunayAlgorithm(_pointCoordinates, _triangle);
            
            Debug.Log($"Super Triangle:\nV0: {_triangle.vertices[0]}\nV1: {_triangle.vertices[1]}\nV2: {_triangle.vertices[2]}");
            Draw(triangles);
        }

        private void Draw(List<Triangle> triangles)
        {
            if (_triangle == null || _triangle.vertices[0].Vec == new Vector2(-1, -1))
                return;

            Debug.DrawLine(_triangle.vertices[0].Vec, _triangle.vertices[1].Vec, Color.green, 500);
            Debug.DrawLine(_triangle.vertices[1].Vec, _triangle.vertices[2].Vec, Color.green, 500);
            Debug.DrawLine(_triangle.vertices[2].Vec, _triangle.vertices[0].Vec, Color.green, 500);
            
            foreach (Vertex p in _pointCoordinates)
                Debug.DrawLine(p.Vec, p.Vec + Vector2.up * 10f, Color.red, 500);

            var edges = new List<Edge>();
            foreach (var triangle in triangles)
            {
                edges.Add(new Edge(triangle.vertices[0], triangle.vertices[1]));
                edges.Add(new Edge(triangle.vertices[1], triangle.vertices[2]));
                edges.Add(new Edge(triangle.vertices[2], triangle.vertices[0]));
            }

            foreach (var edge in edges)
                Debug.DrawLine(edge.pointA.Vec , edge.pointB.Vec, Color.cyan, 500);
        }
    }
}