using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SpawnerDistance : MonoBehaviour, ISpawner
{
    protected GameObject objPrefab;
    protected GameObject objSpawnPos;
    protected GameObject currentObj;
    protected int objOrderLayer = 0;
    [SerializeField] protected string prefabName = "";
    [SerializeField] protected string spawnPosName = "";
    [SerializeField] protected float distanceTrigger = 0f;

    private void Awake()
    {
        this.objPrefab = GameObject.Find(prefabName);
        this.objSpawnPos = GameObject.Find(spawnPosName);
        this.currentObj = Instantiate(this.objPrefab);
        this.objOrderLayer = (int)this.objPrefab.transform.position.z;
        this.objPrefab.SetActive(false);
    }

    public virtual void Spawn()
    {
        Vector3 vector3 = this.objSpawnPos.transform.position;
        vector3.x = 0;
        vector3.z = this.objOrderLayer;

        this.currentObj = Instantiate(this.objPrefab, vector3, this.objPrefab.transform.rotation);
        this.currentObj.SetActive(true);
        this.currentObj.transform.parent = transform;
    }
}
