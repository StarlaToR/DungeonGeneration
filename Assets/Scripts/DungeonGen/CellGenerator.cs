  //using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;

//using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

namespace Generation_Procedural
{
    public struct DungeonParameter
    {
        public int seed;
        public int roomQuantity;
        public Vector2 radius;
        public RandomFunction randomFunction;
        public Vector2 heightLimit;
        public Vector2 widthLimit;
        public float heightWithRatio;
        public float separationNumb;
        public bool isDebugActive;
    }


    public class CellsGenerator
    {
        float penetrationThreshold = 0.001f;
        float zeroThreshold = 0.00001f;


        //-----------------------------------------------------------------------------------------------------------//
        //---------------------------------------------- Cell Generation --------------------------------------------//
        //
        // Beginning of the algorythm, create randomly cells in a determined radius

        private Vector2 GetRandomSpawnPoint(Vector2 radius)
        {
            float angle = 2 * Mathf.PI * RandomGenerator.RandomFloat(0, 1);
            return new Vector2(radius.x * RandomGenerator.RandomFloat(0, 1) * Mathf.Cos(angle), radius.y * RandomGenerator.RandomFloat(0, 1) * Mathf.Sin(angle));
        }

        public List<Cell> GenerateCells(int number, Vector2 radius, RandomFunction random, Vector2 heightLimit, Vector2 widthLimit, float heightWidthRatio)
        {
            List<Cell> cells = new List<Cell>();

            for (int i = 0; i < number; i++)
            {
                Cell newCell = new Cell();
                newCell.id = i;
                newCell.position = GetRandomSpawnPoint(radius);

                switch (random)
                {
                    default:
                        newCell.size = new Vector2(RandomGenerator.RandomInt((int)widthLimit.x, (int)widthLimit.y), RandomGenerator.RandomInt((int)heightLimit.x, (int)heightLimit.y));
                        break;
                }

                cells.Add(newCell);
            }

            return cells;
        }

        //-----------------------------------------------------------------------------------------------------------//
        //------------------------------------ Separation Steering Behavior -----------------------------------------//
        //
        // First phase of separation, split cells using simple collisions and separation steering

        private Vector2 CheckCollisionBetweenCells(Cell cell1, Cell cell2)
        {
            //Check collision
            if ((Mathf.Abs(cell1.position.x - cell2.position.x) >= (cell1.size.x + cell2.size.x) / 2f) ||
                (Mathf.Abs(cell1.position.y - cell2.position.y) >= (cell1.size.y + cell2.size.y) / 2f))
            {
                return Vector2.zero;
            }

            //Compute penetration
            float penetrationX = (cell1.size.x + cell2.size.x) / 2f - Mathf.Abs(cell1.position.x - cell2.position.x);
            float penetrationY = (cell1.size.y + cell2.size.y) / 2f - Mathf.Abs(cell1.position.y - cell2.position.y);

            if (penetrationX < 0)
                Debug.Log("Penetration negative : " + penetrationX + ", a = " + (cell1.size.x + cell2.size.x) / 2f + ", b = " + Mathf.Abs(cell1.position.x - cell2.position.x));
            if (penetrationY < 0)
                Debug.Log("Penetration negative : " + penetrationY + ", a = " + (cell1.size.y + cell2.size.y) / 2f + ", b = " + Mathf.Abs(cell1.position.y - cell2.position.y));

            return new Vector2(penetrationX, penetrationY);
        }

        public int SeparateCells(List<Cell> cells, float iterationRatio)
        {
            int nb_modif = 0;
            float cooling = Mathf.Lerp(1f, 1f, iterationRatio);

            for (int i = 0; i < cells.Count; i++)
            {
                for (int j = i + 1; j < cells.Count; j++)
                {
                    Vector2 locationDiff = cells[i].position - cells[j].position;
                    float distSqr = locationDiff.sqrMagnitude;

                    if (distSqr > ((cells[i].size + cells[j].size) / 2).sqrMagnitude)
                        continue;

                    if (distSqr == 0)
                    {
                        Vector2 force = new Vector2(RandomGenerator.RandomFloat(-1f, 1f), RandomGenerator.RandomFloat(-1f, 1f));
                        cells[i].position += force * 0.5f;
                        cells[j].position -= force * 0.5f;

                        nb_modif += 1;
                        continue;
                    }

                    Vector2 penetration = CheckCollisionBetweenCells(cells[i], cells[j]);

                    if (penetration.x > zeroThreshold &
                        penetration.y > zeroThreshold &
                        penetration.sqrMagnitude > penetrationThreshold)
                    {
                        Vector2 force = Vector2.zero;
                        if (penetration.x < penetration.y)
                            force.x += penetration.x * Mathf.Sign(locationDiff.x);
                        else
                            force.y += penetration.y * Mathf.Sign(locationDiff.y);

                        cells[i].position += force * cooling * 0.5f;
                        cells[j].position -= force * cooling * 0.5f;

                        nb_modif += 1;
                    }
                }
            }

            return nb_modif;
        }

        public int ComputeNbCollision(List<Cell> cells)
        {
            int collision = 0;
            for (int i = 0; i < cells.Count; i++)
            {
                for (int j = i + 1; j < cells.Count; j++)
                {
                    Vector2 locationDiff = cells[i].position - cells[j].position;
                    float distSqr = locationDiff.sqrMagnitude;
                    if (distSqr > ((cells[i].size + cells[j].size) / 2).sqrMagnitude || distSqr <= 0)
                        continue;

                    Vector2 penetration = CheckCollisionBetweenCells(cells[i], cells[j]);
                    if (penetration.x > zeroThreshold &
                        penetration.y > zeroThreshold &
                        penetration.sqrMagnitude > penetrationThreshold)
                    {
                        collision += 1;
                    }
                }
            }

            return collision;
        }

        public List<Cell> GetCollidedCells(List<Cell> cells)
        {
            List<Cell> collided = new List<Cell>();
            for (int i = 0; i < cells.Count; i++)
            {
                for (int j = i + 1; j < cells.Count; j++)
                {
                    Vector2 locationDiff = cells[i].position - cells[j].position;
                    float distSqr = locationDiff.sqrMagnitude;
                    if (distSqr > ((cells[i].size + cells[j].size) / 2).sqrMagnitude || distSqr <= 0)
                        continue;
                    Vector2 penetration = CheckCollisionBetweenCells(cells[i], cells[j]);
                    if (penetration.x > zeroThreshold &
                        penetration.y > zeroThreshold &
                        penetration.sqrMagnitude > penetrationThreshold)
                    {
                        if (!collided.Contains(cells[i]))
                            collided.Add(cells[i]);

                        if (!collided.Contains(cells[j]))
                            collided.Add(cells[j]);
                    }
                }
            }

            return collided;
        }

        //-----------------------------------------------------------------------------------------------------------//
        //------------------------------------- Grid Separation Behaviors -------------------------------------------//
        //
        // Second phase of separation, put cells on grid and separate those who still collides.
        // This grid will later be used to create paths between rooms.

        public List<List<int>> CreateGridFromCells(List<Cell> cells, Vector4 gridDim)
        {
            List<List<int>> grid = new List<List<int>>();
            for (float i = 0; i < (int)(gridDim.y - gridDim.x); i += 0.5f)
            {
                List<int> column = new List<int>();
                for (float j = 0; j < (int)(gridDim.w - gridDim.z); j += 0.5f)
                    column.Add(-1);

                grid.Add(column);
            }

            for (int i = 0; i < cells.Count; i++)
            {
                FitCellPositionToGrid(cells[i]);
                AddCellToGrid(grid, gridDim, cells[i]);
            }

            Debug.Log("There are still " + ComputeNbCollision(cells) + " collisions after grid fitting.");

            return grid;
        }

        private void AddCellToGrid(List<List<int>> grid, Vector4 gridDim, Cell cell)
        {
            int x0 = (int)((cell.position.x - gridDim.x) * 2 - cell.size.x);
            int y0 = (int)((cell.position.y - gridDim.z) * 2 - cell.size.y);

            for (int i = 0; i < cell.size.x * 2; i++)
                for (int j = 0; j < cell.size.y * 2; j++)
                    grid[x0 + i][y0 + j] = cell.id;
        }

        public Vector4 GetGridDim(List<Cell> cells)
        {
            Vector4 extend = new Vector4(float.MaxValue, float.MinValue, float.MaxValue, float.MinValue);

            foreach (Cell cell in cells)
            {
                float left = cell.position.x - cell.size.x / 2;
                float right = cell.position.x + cell.size.x / 2;
                float bottom = cell.position.y - cell.size.y / 2;
                float top = cell.position.y + cell.size.y / 2;

                if (left < extend.x) extend.x = left;
                if (right > extend.y) extend.y = right;
                if (bottom < extend.z) extend.z = bottom;
                if (top > extend.w) extend.w = top;
            }

            extend.x = (int)extend.x - 5;
            extend.y = (int)extend.y + 5;
            extend.z = (int)extend.z - 5;
            extend.w = (int)extend.w + 5;

            return extend;
        }

        private void FitCellPositionToGrid(Cell cell)
        {
            float newX = (int)(cell.position.x);
            float newY = (int)(cell.position.y);

            if (cell.position.x < 0)
                newX -= 1f;

            if (cell.position.x > newX + 0.5f)
            {
                newX += 0.5f;
            }

            if (cell.position.y < 0)
                newY -= 1f;
            if (cell.position.y < newY + 0.5f)
            {
                newY -= 0.5f;
            }

            cell.position = new Vector2(newX, newY);
        }

        public Texture2D GetTextureFromGrid(List<List<int>> grid, List<int> roomIds, List<int> pathIds, int cellsNum)
        {
            int width = grid.Count;
            int height = grid[0].Count;

            Color[] colorMap = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (grid[x][y] == -1)
                        colorMap[y * width + x] = Color.black;
                    else if (roomIds.Contains(grid[x][y]))
                        colorMap[y * width + x] = Color.green;
                    else if (pathIds.Contains(grid[x][y]))
                        colorMap[y * width + x] = Color.cyan;
                    else
                        colorMap[y * width + x] = Color.Lerp(Color.red, Color.blue, (float)grid[x][y] / (float)cellsNum);
                }
            }

            Texture2D texture = new Texture2D(width, height);

            texture.filterMode = FilterMode.Point;
            texture.wrapMode = TextureWrapMode.Clamp;

            texture.SetPixels(colorMap);
            texture.Apply();

            return texture;

        }

        //-----------------------------------------------------------------------------------------------------------//
        //------------------------------------------ Path Creations -------------------------------------------------//

        private List<Cell> ComputePathBetweenRooms(RoomTreeNode roomA, RoomTreeNode roomB, float corridorWitdh,
                                                List<Cell> cells, List<Cell> rooms, List<List<int>> grid, Vector4 gridDim)
        {
            Vector2 startingPoint = roomA.cell.position;
            startingPoint.x -= gridDim.x;
            startingPoint.y -= gridDim.z;
            startingPoint *= 2f;
            Vector2 endingPoint = roomB.cell.position;
            endingPoint.x -= gridDim.x;
            endingPoint.y -= gridDim.z;
            endingPoint *= 2f;

            Vector2 line = endingPoint - startingPoint;

            if (Mathf.Abs(line.x) > Mathf.Abs(line.y))
                return ComputePathWithHighX(startingPoint, endingPoint, corridorWitdh, grid, gridDim, cells, rooms);
            else
                return ComputePathWithHighY(startingPoint, endingPoint, corridorWitdh, grid, gridDim, cells, rooms);
        }

        private List<Cell> ComputePathWithHighX(Vector2 startingPoint, Vector2 endingPoint, float corridorWidth, List<List<int>> grid,
                                                Vector4 gridDim, List<Cell> cells, List<Cell> rooms, bool GetSurroundings = true)
        {
            List<Cell> path = new List<Cell>();
            List<int> ids = new List<int>();

            if (startingPoint.x > endingPoint.x)
            {
                Vector2 temp = startingPoint;
                startingPoint = endingPoint;
                endingPoint = temp;
            }

            float slopeRatio = (endingPoint.y - startingPoint.y) / (endingPoint.x - startingPoint.x);
            float slopeBase = startingPoint.y - slopeRatio * startingPoint.x;

            Vector2 line = endingPoint - startingPoint;

            // Debug.DrawLine(new Vector3(startingPoint.x / 2f + gridDim.x, startingPoint.y / 2f + gridDim.z, 0),
            //             new Vector3(endingPoint.x / 2f + gridDim.x, endingPoint.y / 2f + gridDim.z, 0), Color.blue, 5000);

            for (float fx = startingPoint.x; fx <= endingPoint.x; fx += 0.5f)
            {
                float fy = slopeRatio * fx + slopeBase;

                int x = (int)fx;
                int y = (int)fy;

                int id = grid[x][y];

                if (!ids.Contains(id))
                {
                    if (id == -1)
                    {
                        Cell newCell = AddMinCellInPath(cells, grid, gridDim, new Vector2((float)x / 2f + gridDim.x + 0.25f, (float)y / 2f + gridDim.z + 0.25f));
                        AddCellToGrid(grid, gridDim, newCell);
                        path.Add(newCell);
                        ids.Add(newCell.id);
                    }
                    else if (!rooms.Contains(cells[id]))
                    {
                        path.Add(cells[id]);
                        ids.Add(id);
                    }
                }

                if (GetSurroundings)
                {
                    Vector2 normal = new Vector2(-line.y, line.x);
                    Vector2 n_startingPoint = new Vector2(fx, fy) + normal.normalized * corridorWidth * 2;
                    Vector2 n_endingPoint = new Vector2(fx, fy) - normal.normalized * corridorWidth * 2;

                    path.AddRange(ComputePathWithHighY(n_startingPoint, n_endingPoint, corridorWidth, grid, gridDim, cells, rooms, false));
                }
                else
                {
                    Vector2 normal = new Vector2(-line.y, line.x);
                    Vector2 n_startingPoint = new Vector2(fx, fy) + normal.normalized;
                    Vector2 n_endingPoint = new Vector2(fx, fy) - normal.normalized;
                    // Debug.DrawLine(new Vector3(n_startingPoint.x / 2f + gridDim.x, n_startingPoint.y / 2f + gridDim.z, 0),
                    //     new Vector3(n_endingPoint.x / 2f + gridDim.x, n_endingPoint.y / 2f + gridDim.z, 0), Color.magenta, 5000);
                }
            }

            return path;
        }

        private List<Cell> ComputePathWithHighY(Vector2 startingPoint, Vector2 endingPoint, float corridorWidth, List<List<int>> grid,
                                                Vector4 gridDim, List<Cell> cells, List<Cell> rooms, bool GetSurroundings = true)
        {
            List<Cell> path = new List<Cell>();
            List<int> ids = new List<int>();

            if (startingPoint.y > endingPoint.y)
            {
                Vector2 temp = startingPoint;
                startingPoint = endingPoint;
                endingPoint = temp;
            }

            float slopeRatio = (endingPoint.y - startingPoint.y) / (endingPoint.x - startingPoint.x);
            float slopeBase = startingPoint.y - slopeRatio * startingPoint.x;

            Vector2 line = endingPoint - startingPoint;

            //Debug.DrawLine(new Vector3(startingPoint.x / 2f + gridDim.x, startingPoint.y / 2f + gridDim.z, 0),
            // new Vector3(endingPoint.x / 2f + gridDim.x, endingPoint.y / 2f + gridDim.z, 0), Color.blue, 5000);

            for (float fy = startingPoint.y; fy <= endingPoint.y; fy += 0.5f)
            {
                float fx = (fy - slopeBase) / slopeRatio;
                if (endingPoint.x == startingPoint.x)
                    fx = startingPoint.x;

                int x = (int)fx;
                int y = (int)fy;

                int id = grid[x][y];

                if (!ids.Contains(id))
                {
                    if (id == -1)
                    {
                        Cell newCell = AddMinCellInPath(cells, grid, gridDim, new Vector2((float)x / 2f + gridDim.x + 0.25f, (float)y / 2f + gridDim.z + 0.25f));
                        AddCellToGrid(grid, gridDim, newCell);
                        path.Add(newCell);
                        ids.Add(newCell.id);
                    }
                    else if (!rooms.Contains(cells[id]))
                    {
                        path.Add(cells[id]);
                        ids.Add(id);
                    }
                }

                if (GetSurroundings)
                {
                    Vector2 normal = new Vector2(-line.y, line.x);
                    Vector2 n_startingPoint = new Vector2(fx, fy) + normal.normalized * corridorWidth * 2;
                    Vector2 n_endingPoint = new Vector2(fx, fy) - normal.normalized * corridorWidth * 2;

                    path.AddRange(ComputePathWithHighX(n_startingPoint, n_endingPoint, corridorWidth, grid, gridDim, cells, rooms, false));
                }
                else
                {
                    Vector2 normal = new Vector2(-line.y, line.x);
                    Vector2 n_startingPoint = new Vector2(fx, fy) + normal.normalized;
                    Vector2 n_endingPoint = new Vector2(fx, fy) - normal.normalized;
                    //Debug.DrawLine(new Vector3(n_startingPoint.x / 2f + gridDim.x, n_startingPoint.y / 2f + gridDim.z, 0),
                    //    new Vector3(n_endingPoint.x / 2f + gridDim.x, n_endingPoint.y / 2f + gridDim.z, 0), Color.green, 5000);
                }
            }

            return path;
        }

        private Cell AddMinCellInPath(List<Cell> cells, List<List<int>> grid, Vector4 gridDim, Vector2 pos)
        {
            Cell cell = new Cell();
            cell.position = pos;
            cell.size = new Vector2(0.5f, 0.5f);
            cell.id = cells.Count;

            cells.Add(cell);
            AddCellToGrid(grid, gridDim, cell);

            return cell;
        }

        public List<Cell> CreatePaths(List<Cell> cells, List<List<int>> grid, Vector4 gridDim,
                                    List<RoomTreeNode> roomNodes, List<Cell> rooms, float corridorWitdh)
        {
            List<Cell> paths = new List<Cell>();

            for (int i = 0; i < rooms.Count; i++)
            {
                RoomTreeNode currentRoom = roomNodes[i];
                for (int j = 0; j < currentRoom.linkedRooms.Count; j++)
                {
                    RoomTreeNode linkedRoom = currentRoom.linkedRooms[j];
                    paths.AddRange(ComputePathBetweenRooms(currentRoom, linkedRoom, corridorWitdh, cells, rooms, grid, gridDim));
                }
            }

            return paths;
        }

        //-----------------------------------------------------------------------------------------------------------//
        //------------------------------------------ Main functions -------------------------------------------------//

        public List<List<int>> CreateGridFromDungeon(List<Cell> rooms, List<Cell> paths, Vector4 gridDim)
        {
            List<List<int>> grid = new List<List<int>>();
            for (float i = 0; i < (int)(gridDim.y - gridDim.x); i += 0.5f)
            {
                List<int> column = new List<int>();
                for (float j = 0; j < (int)(gridDim.w - gridDim.z); j += 0.5f)
                    column.Add(-1);

                grid.Add(column);
            }

            for (int i = 0; i < rooms.Count; i++)
                AddCellToGrid(grid, gridDim, rooms[i]);

            for (int i = 0; i < paths.Count; i++)
                AddCellToGrid(grid, gridDim, paths[i]);

            return grid;
        }





        public List<Cell> GenerateRooms(DungeonParameter dungeonParameter)
        {
            RandomGenerator.SetSeed(dungeonParameter.seed);

            List<Cell> cells = GenerateCells(dungeonParameter.roomQuantity, dungeonParameter.radius, dungeonParameter.randomFunction, dungeonParameter.heightLimit, dungeonParameter.widthLimit, dungeonParameter.heightWithRatio);

            int i = 1;
            int j = 0;

            System.Diagnostics.Stopwatch sw = null;

            if (dungeonParameter.isDebugActive)
                sw = System.Diagnostics.Stopwatch.StartNew();

            while (i > 0 && j < dungeonParameter.separationNumb)
            {
                j++;
                i = SeparateCells(cells, (float)j / (float)dungeonParameter.separationNumb);
            }


            if (dungeonParameter.isDebugActive)
            {
                sw.Stop();
                Debug.Log("Generation ended with " + j + " loops and it took " + sw.ElapsedMilliseconds + "ms");
                Debug.Log("There are still " + ComputeNbCollision(cells) + " collisions.");
            }
            return cells;
        }

        public List<Cell> SortRooms(List<Cell> cells, Vector2 minSize)
        {
            List<Cell> rooms = new List<Cell>();

            foreach (Cell cell in cells)
                if (cell.size.x >= minSize.x && cell.size.y >= minSize.y)
                    rooms.Add(cell);

            return rooms;
        }
    }
}
