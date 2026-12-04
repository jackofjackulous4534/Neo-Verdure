using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class AStarTest : MonoBehaviour
{
    [SerializeField] AStarManager manager;
    [SerializeField] Transform startTransform;
    [SerializeField] Transform targetTransform;

    [SerializeField] private List<Vector3> path = new List<Vector3>();
    [SerializeField] bool _giveNullNotifications = false;

    private int count = 50;
    [SerializeField] int framesPerRequest = 50;
    private bool fire = true;
    private void FixedUpdate()
    {
        if (!(count < framesPerRequest) && fire)
        {
            RequestAStarPath();
            count = 0;
        }
        count++;
    }

    public void RequestAStarPath()
    {
        path = manager.GetPath(startTransform.position, targetTransform.position);
        if (path == null && _giveNullNotifications)
        {
            Debug.Log("GOT NULL PATH");
        }
    }

    private void OnDrawGizmos()
    {
        if (path == null)
            return;
        if (path.Count < 2)
            return;

        Gizmos.color = Color.red;

        for (int i = 1; i < path.Count; i++)
        {
            if (i < 0 || i > path.Count)
            {
                Debug.LogWarning("wtf i ???");
                return;
            }
            Gizmos.DrawLine(path[i - 1], path[i]);
        }
    }
}
