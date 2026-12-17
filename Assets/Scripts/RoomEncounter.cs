using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class RoomEncounter : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public GameObject door;

    private bool triggered = false;
    private bool cleared = false;
    private List<GameObject> enemies = new List<GameObject>();

    void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        foreach (Transform point in spawnPoints)
        {
            Vector3 pos = point.position;
            if (NavMesh.SamplePosition(point.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                pos = hit.position;

            enemies.Add(Instantiate(enemyPrefab, pos, point.rotation));
        }
    }

    void Update()
    {
        if (!triggered || cleared) return;

        // Destroyed objects compare equal to null in Unity
        enemies.RemoveAll(e => e == null);

        if (enemies.Count == 0)
        {
            cleared = true;
            if (door != null) Destroy(door);
        }
    }
}
