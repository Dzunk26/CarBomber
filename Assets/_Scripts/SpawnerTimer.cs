using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class SpawnerTimer : MonoBehaviour, ISpawner
{
    [Header("Spawner")]
    protected List<GameObject> objects;
    protected GameObject objPrefab;
    protected GameObject spawnPos;
    protected float spawnTimer = 0f;
    protected float spawnDelay = 1f;
    [SerializeField] protected string prefabName = "";
    [SerializeField] protected string spawnPosName = "";
    [SerializeField] protected int maxObj = 0;

    private void Awake()
    {
        this.objPrefab = GameObject.Find(prefabName);
        this.spawnPos = GameObject.Find(spawnPosName);
        this.objPrefab.SetActive(false);
        this.objects = new List<GameObject>();
    }

    private void Update()
    {
        this.Spawn();
        this.removeDead();
    }

    public virtual void Spawn()
    {
        this.spawnTimer += Time.deltaTime;
        if (this.spawnTimer < spawnDelay) return;
        this.spawnTimer = 0f;

        if (objects.Count >= maxObj)
        {
            return;
        }

        GameObject obj = Instantiate(this.objPrefab);
        obj.SetActive(true);
        obj.transform.position = spawnPos.transform.position;
        objects.Add(obj);
    }

    public virtual void removeDead()
    {
        for (int i = 0; i < this.objects.Count; i++)
        {
            if (this.objects[i] == null)
            {
                this.objects.RemoveAt(i);
            }
        }
    }
}
