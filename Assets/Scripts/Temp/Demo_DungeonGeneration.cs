using UnityEngine;
using System.Collections.Generic;
using System.Threading;
using System.Collections;

namespace Generation_Procedural
{
    public class Demo_DungeonGeneration : MonoBehaviour
    {
        [Header("Generation Parameters")]
        [SerializeField] private int seed = 0;
        [SerializeField] private int numberOfRooms = 120;
        [SerializeField] private Vector2 spawnZoneDimension = new Vector2(50, 50);
        [SerializeField] private RandomFunction randomUsed = RandomFunction.RAND;
        [SerializeField] private Vector2 cellHeightMinMax = new Vector2(1, 5);
        [SerializeField] private Vector2 cellWidthMinMax = new Vector2(1, 5);
        [SerializeField] private float cellHeightWidthRatio = 0.4f;
        [SerializeField] private int maxSeparationRound = 1000;
        [SerializeField] private Vector2 roomDimensionMin = new Vector2(4, 4);
        [SerializeField] private float pathWidth = 1;
        [SerializeField] private float percentAcceptEdges = 0.1f;



        [Header("Demo")]
        [SerializeField] private Material roomMat;
        [SerializeField] private Material pathMat;
        [SerializeField] private RoomStruct roomGO;
        [SerializeField] private RoomStruct wallGO;
        [SerializeField] private float[] postStageTimers = new float[(int)DungeonGenerationStage.MAX];


        CellsGenerator generator = new CellsGenerator();
        MinimunSpanningTree minimunSpanningTree = new MinimunSpanningTree();
        DungeonGenerationStage currStage = DungeonGenerationStage.CELL_CREATION;
        List<Cell> cells = new List<Cell>();
        List<Cell> rooms = new List<Cell>();
        List<Cell> paths = new List<Cell>();
        List<List<int>> grid;
        Vector4 gridDim;
        List<RoomTreeNode> roomsFinal;
        List<RoomStruct> roomGOs = new List<RoomStruct>();
        float timer = 0f;
        bool stageDone = false;
        bool coroutineRunning = false;
        int separationRound = 0;

        private DungeonGenerator m_dungeonGenerator;
        private Coroutine currentCoroutine;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            for (int i = 0; i < numberOfRooms; i++)
                roomGOs.Add(Instantiate(roomGO));

            m_dungeonGenerator = GetComponent<DungeonGenerator>();
        }

        // Update is called once per frame
        void Update()
        {


            if (stageDone && !coroutineRunning)
            {
                TimerToNextStage();
                return;
            }

            switch (currStage)
            {
                case DungeonGenerationStage.CELL_CREATION:
                    RandomGenerator.SetSeed(seed);
                    cells = generator.GenerateCells(numberOfRooms, spawnZoneDimension, randomUsed, cellHeightMinMax, cellWidthMinMax, cellHeightWidthRatio);
                    SyncCellsAndGOs();
                    stageDone = true;
                    break;
                case DungeonGenerationStage.CELL_SEPARATION:
                    int collisionNumb = generator.SeparateCells(cells, (float)separationRound / (float)maxSeparationRound);
                    separationRound++;
                    SyncCellsAndGOs();
                    if (collisionNumb == 0)
                        stageDone = true;
                    break;
                case DungeonGenerationStage.CELL_TO_GRID:
                    gridDim = generator.GetGridDim(cells);
                    grid = generator.CreateGridFromCells(cells, gridDim);
                    SyncCellsAndGOs();
                    stageDone = true;
                    break;
                case DungeonGenerationStage.ROOM_SELECTION:

                    StartCoroutine(RoomSelection());
                    break;
                case DungeonGenerationStage.DELAUNAY_CREATION:
                    roomsFinal = minimunSpanningTree.GetMST(rooms, percentAcceptEdges);
                    minimunSpanningTree.DrawDelaunay(postStageTimers[(int)currStage]);
                    stageDone = true;
                    break;
                case DungeonGenerationStage.MST_CREATION:
                    minimunSpanningTree.DrawMST(roomsFinal, postStageTimers[(int)currStage] * 2);
                    stageDone = true;
                    break;
                case DungeonGenerationStage.PATH_CREATION:
                    coroutineRunning = true;
                    StartCoroutine(PathCreation());
                    stageDone = true;
                    break;

                case DungeonGenerationStage.CELL_CLEANING:
                    StopAllCoroutines();
                    coroutineRunning = true;
                    StartCoroutine(CleanRoom());
                    stageDone = true;
                    break;
                case DungeonGenerationStage.WALL:

                    coroutineRunning = true;
                    List<List<int>> dungeonGrid = generator.CreateGridFromDungeon(rooms, paths, gridDim);
                    HandleWalls(dungeonGrid, gridDim);
                    stageDone = true;
                    break;
                default:
                    return;
            }
        }

        public IEnumerator RoomSelection()
        {
            rooms = generator.SortRooms(cells, roomDimensionMin);
            foreach (Cell cell in rooms)
            {
                roomGOs[cell.id].MeshRenderer.material = roomMat;
                yield return new WaitForEndOfFrame();
            }
            stageDone = true;

        }

        public IEnumerator PathCreation()
        {
            paths = generator.CreatePaths(cells, grid, gridDim, roomsFinal, rooms, pathWidth);

            for (int i = roomGOs.Count; i < cells.Count; i++)
                roomGOs.Add(Instantiate(roomGO));

            yield return StartCoroutine(SyncCellsAndGOsCoroutine());

            foreach (Cell cell in paths)
            {
                roomGOs[cell.id].MeshRenderer.material = pathMat;
            }

            coroutineRunning = false;

            yield return null;
        }


        public IEnumerator CleanRoom()
        {
            for (int i = cells.Count - 1; i >= 0; i--)
            {
                if (!paths.Contains(cells[i]) && !rooms.Contains(cells[i]))
                {
                    cells.RemoveAt(i);
                    RoomStruct go = roomGOs[i];
                    roomGOs.Remove(go);
                    Destroy(go.gameObject);
                    yield return new WaitForEndOfFrame();
                }
            }

            stageDone = true;
            coroutineRunning = false;
            yield return null;
        }


        void SyncCellsAndGOs()
        {
            for (int i = 0; i < roomGOs.Count; i++)
            {
                roomGOs[i].transform.position = new Vector3(cells[i].position.x, 0, cells[i].position.y);
                roomGOs[i].transform.localScale = new Vector3(cells[i].size.x, cells[i].size.y, 1);

            }
        }


        IEnumerator SyncCellsAndGOsCoroutine()
        {
            for (int i = 0; i < roomGOs.Count; i++)
            {
                roomGOs[i].transform.position = new Vector3(cells[i].position.x, 0, cells[i].position.y);
                roomGOs[i].transform.localScale = new Vector3(cells[i].size.x, cells[i].size.y, 1);
                yield return new WaitForEndOfFrame();
            }

            yield return null;
        }

        void TimerToNextStage()
        {
            if (timer < postStageTimers[(int)currStage])
            {
                timer += Time.deltaTime;
            }
            else
            {
                currStage++;
                stageDone = false;
                timer = 0;
            }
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
                    Vector3 startWorld = CellCenterWorld(x, y, gridDim);
                    segments.Add(new Segment(startWorld, startWorld, true));
                }

                visited.Add(cell);
            }

            if (wallGO == null)
            {
                Debug.LogWarning("HandleWalls: wallGO prefab is not assigned!");
                return;
            }

            StartCoroutine(SpawnWall(segments));

            
        }


        public IEnumerator SpawnWall(List<Segment> segments)
        {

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
                yield return new WaitForEndOfFrame();
            }

            coroutineRunning = false;
            yield return null;
        }

        private Vector3 CellCenterWorld(int gx, int gy, Vector4 gridDim)
        {
            return new Vector3(gx / 2f + gridDim.x + 0.25f, 0f, gy / 2f + gridDim.z + 0.25f);
        }
    }
}
