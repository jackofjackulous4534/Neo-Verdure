using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
public class TilemapTileAStarData : MonoBehaviour
{
    [SerializeField] float _wallEdgeTileWeight = 0.5f;
    [System.NonSerialized] public Dictionary<Vector3Int, TileAStarData> tilemapData = new Dictionary<Vector3Int, TileAStarData>();
    private Tilemap _selfTilemap;

    private List<Vector3Int> _tempDebug = new List<Vector3Int>();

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

        // Loop through all tiles. If they neighbor a null space then increase weight
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tilemapData.ContainsKey(pos)) {
                    continue;
                }
                TileAStarData currentTile = tilemapData[pos];
                for (int nx = x - 1; nx <= x + 1; nx++)
                {
                    for (int ny = y - 1; ny <= y + 1; ny++)
                    {
                        if (!tilemapData.ContainsKey(new Vector3Int(nx, ny, 0)))
                        {
                            _tempDebug.Add(pos);
                            currentTile.scoreWeight += _wallEdgeTileWeight;
                            continue;
                        }
                    }
                }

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

    [SerializeField] bool _debug = true;
    private void OnDrawGizmos()
    {
        if (!_debug) return;
        Gizmos.color = Color.tomato;
        foreach (Vector3Int position in _tempDebug)
        {
            Gizmos.DrawWireSphere(new Vector3(position.x + 0.5f, position.y + 0.5f, 0), 0.4f);
        }
    }
}
