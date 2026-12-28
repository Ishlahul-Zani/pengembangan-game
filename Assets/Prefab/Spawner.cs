using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float interval = 2f; // detik

    void Start()
    {
        InvokeRepeating("SpawnObject", 0f, interval);
    }

    void SpawnObject()
    {
        GameObject obj = Instantiate(prefab, transform.position, transform.rotation);

        Destroy(obj, 5f);
    }
}

