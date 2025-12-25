using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : SpawnerDistance
{
    private void Reset()
    {
        this.prefabName = "RoadPrefab";
        this.spawnPosName = "RoadSpawnPosition";
        this.distanceTrigger = 10f;
    }

    private void FixedUpdate()
    {
        this.UpdateRoad();
    }

    private void UpdateRoad()
    {
        float distance = Vector2.Distance(this.objSpawnPos.transform.position, this.currentObj.transform.position);
        if (distance > distanceTrigger)
        {
            this.Spawn();
        }
    }
}
