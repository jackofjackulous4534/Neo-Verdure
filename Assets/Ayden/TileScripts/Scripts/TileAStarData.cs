using UnityEngine;

public class TileAStarData
{
    public Vector3Int selfPos;
    public TileAStarData parentTile;
    public float gScore;
    public float hScore;

    public float FScore()
    {
        return (gScore + hScore) * scoreWeight;
    }

    public float scoreWeight = 1f;
}
