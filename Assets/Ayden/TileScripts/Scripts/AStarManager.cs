using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
[RequireComponent(typeof(TilemapTileAStarData))]
public class AStarManager : MonoBehaviour
{
    private TilemapTileAStarData _selfTileData;
    private Tilemap _selfTilemap;
    [SerializeField] int _maxIterations = 10000;

    private void Awake()
    {
        _selfTileData = GetComponent<TilemapTileAStarData>();
        _selfTilemap = GetComponent<Tilemap>();
    }

    private float GetDistanceScore(TileAStarData tile, TileAStarData target, float offset = 0)
    {
        return (_selfTilemap.CellToWorld(tile.selfPos) - _selfTilemap.CellToWorld(target.selfPos)).magnitude + offset;
    }

    private void SetTileCost(TileAStarData tile, TileAStarData start, TileAStarData target, float offset = 0)
    {
        tile.gScore = GetDistanceScore(tile, start, offset);
        tile.hScore = GetDistanceScore(tile, target);
    }

    /// <summary>
    /// Returns null on failure.
    /// On success returns a List&lt;Vector3Int&gt; of all positions in the path, ordered from the start position leading to the target position.
    /// </summary>
    /// <param name="startPos"></param>
    /// <param name="targetPos"></param>
    /// <returns></returns>
    public List<Vector3> GetPath(Vector3 startPos, Vector3 targetPos)
    {
        Profiler.BeginSample("Preping Pathfinding");
        TileAStarData startTile = _selfTileData.GetTileData(_selfTilemap.WorldToCell(startPos));
        TileAStarData targetTile = _selfTileData.GetTileData(_selfTilemap.WorldToCell(targetPos));
        if (startTile == null || targetTile == null)
        {
            Profiler.EndSample();
            return null;
        }
        
        List<TileAStarData> openTiles = new List<TileAStarData>();
        List<TileAStarData> closedTiles = new List<TileAStarData>();

        List<Vector3> finalPath = new List<Vector3>();

        bool foundPath = false;
        int currentIteration = 0;
        TileAStarData currentTile;

        SetTileCost(startTile, startTile, targetTile);
        openTiles.Add(startTile);
        Profiler.EndSample();
        // Setup done, start looking for path.
        Profiler.BeginSample("Getting the path made");
        while (!foundPath)
        {
            openTiles = openTiles.OrderBy(t => t.FScore()).ToList();
            currentTile = openTiles[0];
            openTiles.RemoveAt(0);
            closedTiles.Add(currentTile);

            if (currentTile == targetTile)
            {
                foundPath = true;
            }
            for (int x = currentTile.selfPos.x - 1; x <= currentTile.selfPos.x + 1; x++)
            {
                for (int y = currentTile.selfPos.y - 1; y <= currentTile.selfPos.y + 1; y++)
                {
                    if (x == currentTile.selfPos.x && y == currentTile.selfPos.y)
                        continue;
                    TileAStarData neighborTile = _selfTileData.GetTileData(new Vector3Int(x, y, 0));
                    if (neighborTile == null || closedTiles.Contains(neighborTile))
                        continue;

                    if (!openTiles.Contains(neighborTile) || neighborTile.gScore > GetDistanceScore(neighborTile, startTile, currentTile.gScore))
                    {
                        SetTileCost(neighborTile, currentTile, targetTile, currentTile.gScore);
                        neighborTile.parentTile = currentTile;
                        if (!openTiles.Contains(neighborTile))
                        {
                            openTiles.Add(neighborTile);
                        }
                    }
                }
            }
            currentIteration++;
            if (currentIteration >= _maxIterations)
            {
                Profiler.EndSample();
                return null;
            }
        }
        Profiler.EndSample();
        // Path found, make it into a list of points to be returned.
        currentIteration = 0;
        bool madePath = false;
        TileAStarData current = targetTile;
        Profiler.BeginSample("Constucting path list");
        while (!madePath)
        {
            finalPath.Add(_selfTilemap.CellToWorld(current.selfPos) + _selfTilemap.cellSize / 2);
            if (current == startTile)
            {
                madePath = true;
                break;
            }
               
            if (current.parentTile == null)
            {
                Profiler.EndSample();
                return null;
            }
            current = current.parentTile;
            currentIteration++;
            if (currentIteration >= _maxIterations)
            {
                Profiler.EndSample();
                return null;
            }
        }

        finalPath.Reverse();
        Profiler.EndSample();
        return finalPath;
    }

}
