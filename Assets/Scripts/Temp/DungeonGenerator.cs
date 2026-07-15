using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;

namespace Generation_Procedural
{
    public class DungeonGenerator : MonoBehaviour
    {
        [Header("Generation Parameters")]
        private const int m_chestWallDistance = 1;
        [SerializeField] private int m_seed = 0;
        [SerializeField] private int numberOfRooms = 120;
        [SerializeField] private Vector2 spawnZoneDimension = new Vector2(50, 50);
        [SerializeField] private RandomFunction randomUsed = RandomFunction.RAND;
        [SerializeField] private Vector2 cellHeightMinMax = new Vector2(1, 5);
        [SerializeField] private Vector2 cellWidthMinMax = new Vector2(1, 5);
        [SerializeField] private float cellHeightWidthRatio = 0.4f;
        [SerializeField] private int maxSeparationRound = 1000;
        [SerializeField] private Vector2 roomDimensionMin = new Vector2(4, 4);
        [SerializeField] private float pathWidth = 1;

        [Header("Demo")]
        [SerializeField] private Material roomMat;
        [SerializeField] private Material pathMat;
        [SerializeField] private RoomStruct roomGO;
        [SerializeField] private RoomStruct wallGO;
        [SerializeField] private GameObject m_playerGO;
        [SerializeField] private NavMeshSurface m_navMeshSurface;

        [Header("Chest Variables")]
        [SerializeField] private GameObject[] m_chestGO;

        [Header("Delaunay + MST")]
        [SerializeField]
        private float percentAcceptEdges = 0.1f;

        [Header("Debug")]
        [SerializeField] private bool showDelaunay;
        [SerializeField] private bool drawDelaunay = false;
        [SerializeField] private bool drawMST = true;

        CellsGenerator generator = new CellsGenerator();
        List<Cell> cells = new List<Cell>();
        List<Cell> rooms = new List<Cell>();
        List<Cell> paths = new List<Cell>();
        List<List<int>> grid;
        Vector4 gridDim;
        List<RoomStruct> roomGOs = new List<RoomStruct>();

        private List<MeshFilter> _filters = new List<MeshFilter>();

        [SerializeField] Material mat;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            DungeonParameter dungeonParameter = new DungeonParameter();
            dungeonParameter.seed = m_seed;
            dungeonParameter.roomQuantity = numberOfRooms;
            dungeonParameter.radius = spawnZoneDimension;
            dungeonParameter.randomFunction = randomUsed;
            dungeonParameter.heightLimit = cellHeightMinMax;
            dungeonParameter.widthLimit = cellWidthMinMax;
            dungeonParameter.heightWithRatio = cellHeightWidthRatio;
            dungeonParameter.separationNumb = maxSeparationRound;
            dungeonParameter.isDebugActive = false;

            cells = generator.GenerateRooms(dungeonParameter);

            gridDim = generator.GetGridDim(cells);
            grid = generator.CreateGridFromCells(cells, gridDim);

            rooms = generator.SortRooms(cells, roomDimensionMin);

            MinimunSpanningTree minimunSpanningTree = new MinimunSpanningTree();
            minimunSpanningTree.showDelaunay = drawDelaunay;
            minimunSpanningTree.showMST = drawMST;
            List<RoomTreeNode> roomsFinal = minimunSpanningTree.GetMST(rooms, percentAcceptEdges);

            paths = generator.CreatePaths(cells, grid, gridDim, roomsFinal, rooms, pathWidth);

            Debug.Log("There are " + generator.ComputeNbCollision(cells) + " collisions after path creation.");

            for (int i = 0; i < roomGOs.Count; i++)
                if (paths.Contains(cells[i]))
                    roomGOs[i].GetComponent<MeshRenderer>().material = pathMat;

            List<List<int>> dungeonGrid = generator.CreateGridFromDungeon(rooms, paths, gridDim);

            List<int> roomIds = new List<int>();
            List<int> pathIds = new List<int>();

            for (int i = 0; i < rooms.Count; i++)
                roomIds.Add(rooms[i].id);

            for (int i = 0; i < paths.Count; i++)
                pathIds.Add(paths[i].id);

            mat.mainTexture = generator.GetTextureFromGrid(dungeonGrid, roomIds, pathIds, rooms.Count + paths.Count);


            foreach (Cell cell in rooms)
                AddRoom(roomMat, cell);

            foreach (Cell cell in paths)
                AddRoom(pathMat, cell);

            Debug.Log("Number of rooms : " + roomGOs.Count);
            HandleWalls(dungeonGrid, gridDim);

            m_navMeshSurface.BuildNavMesh();
            m_playerGO.transform.position = new Vector3(paths[1].position.x, 0.5f, paths[1].position.y);

            HandleChest();
        }

        private void AddRoom(Material mat, Cell cell)
        {
            RoomStruct room = Instantiate(roomGO);
            room.transform.position = new Vector3(cell.position.x, 0, cell.position.y);
            room.transform.localScale = new Vector3(cell.size.x, cell.size.y, 1);
            room.MeshRenderer.material = mat;
            _filters.Add(room.MeshFilter);
            roomGOs.Add(room);
        }


        public void HandleWalls(List<List<int>> dungeonGrid, Vector4 gridDim)
        {
            if (dungeonGrid == null || dungeonGrid.Count == 0) return;

            int width = dungeonGrid.Count;
            int height = dungeonGrid[0].Count;

            HashSet<Vector2Int> wallCells = new HashSet<Vector2Int>();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (dungeonGrid[x][y] == -1) continue;

                    bool isWall = false;
                    if (x + 1 >= width || dungeonGrid[x + 1][y] == -1) isWall = true;
                    else if (x - 1 < 0 || dungeonGrid[x - 1][y] == -1) isWall = true;
                    else if (y + 1 >= height || dungeonGrid[x][y + 1] == -1) isWall = true;
                    else if (y - 1 < 0 || dungeonGrid[x][y - 1] == -1) isWall = true;

                    if (isWall) wallCells.Add(new Vector2Int(x, y));
                }
            }

            if (wallCells.Count == 0) return;

            HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
            List<Segment> segments = new List<Segment>();

            foreach (Vector2Int cell in wallCells)
            {
                if (visited.Contains(cell)) continue;

                int x = cell.x;
                int y = cell.y;

                bool canRight = wallCells.Contains(new Vector2Int(x + 1, y));
                bool canUp = wallCells.Contains(new Vector2Int(x, y + 1));

                if (canRight)
                {
                    int endX = x;
                    while (wallCells.Contains(new Vector2Int(endX + 1, y)))
                    {
                        endX++;
                        visited.Add(new Vector2Int(endX, y));
                    }

                    Vector3 startWorld = CellCenterWorld(x, y, gridDim);
                    Vector3 endWorld = CellCenterWorld(endX, y, gridDim);
                    segments.Add(new Segment(startWorld, endWorld, true));
                }
                else if (canUp)
                {
                    int endY = y;
                    while (wallCells.Contains(new Vector2Int(x, endY + 1)))
                    {
                        endY++;
                        visited.Add(new Vector2Int(x, endY));
                    }

                    Vector3 startWorld = CellCenterWorld(x, y, gridDim);
                    Vector3 endWorld = CellCenterWorld(x, endY, gridDim);
                    segments.Add(new Segment(startWorld, endWorld, false));
                }
                else
                {
                    Vector3 startWorld = CellCenterWorld(x, y,gridDim);
                    segments.Add(new Segment(startWorld, startWorld, true));
                }

                visited.Add(cell);
            }

            if (wallGO == null)
            {
                Debug.LogWarning("HandleWalls: wallGO prefab is not assigned!");
                return;
            }

            foreach (Segment seg in segments)
            {
                Vector3 a = seg.start;
                Vector3 b = seg.end;
                Vector3 mid = (a + b) * 0.5f;

                float lengthWorld = seg.horizontal ? (Mathf.Abs(b.x - a.x) + 0.5f) : (Mathf.Abs(b.z - a.z) + 0.5f);
                lengthWorld += 0.01f;


                RoomStruct w = Instantiate(wallGO, mid, Quaternion.identity, transform);
                Transform transform1 = w.transform;
                w.transform.rotation = Quaternion.LookRotation(seg.horizontal ? Vector3.right : Vector3.forward, Vector3.up);

                Vector3 localScale = transform1.localScale;
                localScale.z = lengthWorld;
                localScale.y *= 1.5f;
                transform1.localScale = localScale;

                float prefabHeight = 1f;
                MeshFilter meshFilter = w.GetComponentInChildren<MeshFilter>();
                if (meshFilter != null)
                {
                    Bounds bnd = meshFilter.sharedMesh.bounds;
                    prefabHeight = Mathf.Abs(bnd.size.y * w.transform.localScale.y);
                }

                w.transform.position += Vector3.up * (prefabHeight * 0.5f);
            }

            Debug.Log($"Walls: wallCells={wallCells.Count}, mergedSegments={segments.Count}");
        }

        private Vector3 CellCenterWorld(int gx, int gy, Vector4 gridDim)
        {
            return new Vector3(gx / 2f + gridDim.x + 0.25f, 0f, gy / 2f + gridDim.z + 0.25f);
        }

        private void HandleChest()
        {
            for (int i = 0; i < rooms.Count; i++)
            {

                Vector2 haflSize = rooms[i].size / 2;
                bool horizontal = RandomGenerator.RandomInt(0, 2) == 1 ? true : false;
                Vector3 position = Vector3.zero;

                {
                    int forwardRatio = (horizontal ? 0 : 1);
                    int rightRatio = (horizontal ? 1: 0);

                    int sign = RandomGenerator.RandomInt(0, 2) == 1 ? 1 : -1;
                    float minPosition = (haflSize.y - m_chestWallDistance) * forwardRatio  + (haflSize.x - m_chestWallDistance) * rightRatio;

                    float Yposition = sign * forwardRatio * ( minPosition) + rooms[i].position.y;
                    float Xposition = sign * rightRatio* ( minPosition) + rooms[i].position.x;
                    position = new Vector3(Xposition, 0, Yposition);

                }



                Vector3 centerRoom = new Vector3(rooms[i].position.x, 0, rooms[i].position.y);

                float angle = Vector3.SignedAngle(Vector3.forward, centerRoom - position, Vector3.up);

                Quaternion rot = Quaternion.Euler(0, angle, 0);
                int index = RandomGenerator.RandomInt(0, m_chestGO.Length);
                GameObject instance = GameObject.Instantiate(m_chestGO[index], position, rot);


                instance.transform.localScale /= 2;

            }
        }
    }
}