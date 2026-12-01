using NUnit.Framework;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class TilemapTileAStarData : MonoBehaviour
{
    [System.NonSerialized] public Dictionary<Vector3Int, TileAStarData> tilemapData = new Dictionary<Vector3Int, TileAStarData>();
    private Tilemap _selfTilemap;

    private void Awake()
    {
        _selfTilemap = GetComponent<Tilemap>();
    }

    private void Start()
    {
        GenerateNewTileDataset();
    }

    public void GenerateNewTileDataset()
    {
        tilemapData = new Dictionary<Vector3Int, TileAStarData>();

        // Initial Setup, loop through all positions of tilemap. If a tile exists there, add it to the tiles list.
        BoundsInt bounds = _selfTilemap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (_selfTilemap.GetTile(pos) == null)
                {
                    continue;
                }
                TileAStarData tileData = new TileAStarData();
                tileData.selfPos = pos;
                tilemapData.Add(pos, tileData);
            }
        }


    }

    public TileAStarData GetTileData(Vector3Int tilePosition)
    {
        if (tilemapData.ContainsKey(tilePosition))
            return tilemapData[tilePosition];
        else
            return null;
    }

    public void SetTileData(TileAStarData data, Vector3Int key)
    {
        if (tilemapData.ContainsKey(key))
            tilemapData[key] = data;
        else
            tilemapData.Add(key, data);
    }
}
