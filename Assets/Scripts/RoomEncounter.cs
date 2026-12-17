using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class RoomEncounter : MonoBehaviour
{
    [Header("Regular Enemies")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;     // one enemy spawns at each point

    [Header("Door")]
    public GameObject door;             // removed when the room is cleared

    [Header("Boss (optional, final room only)")]
    public GameObject bossPrefab;       // leave empty for rooms without a boss
    public Transform bossSpawnPoint;
    public float bossSpawnDelay = 2f;   // pause after the last enemy dies
    public GameObject winScreen;        // the YOU WIN text, disabled in the scene

    private bool triggered = false;
    private bool enemiesCleared = false;
    private bool bossSpawned = false;
    private bool cleared = false;
    private List<GameObject> enemies = new List<GameObject>();
    private GameObject boss;

    void OnTriggerStay(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        foreach (Transform point in spawnPoints)
            enemies.Add(Spawn(enemyPrefab, point));
    }

    GameObject Spawn(GameObject prefab, Transform point)
    {
        // Snap to the NavMesh so the agent doesn't error out
        Vector3 pos = point.position;
        if (NavMesh.SamplePosition(point.position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            pos = hit.position;

        return Instantiate(prefab, pos, point.rotation);
    }

    void Update()
    {
        if (!triggered || cleared) return;

        // Phase 1: wait for the regular enemies to die
        if (!enemiesCleared)
        {
            enemies.RemoveAll(e => e == null);
            if (enemies.Count > 0) return;

            enemiesCleared = true;

            if (bossPrefab == null)
            {
                OpenDoor();
                return;
            }

            Invoke(nameof(SpawnBoss), bossSpawnDelay);
            return;
        }

        // Phase 2: wait for the boss to die
        if (bossSpawned && boss == null)
        {
            if (winScreen != null) winScreen.SetActive(true);
            OpenDoor();
        }
    }

    void SpawnBoss()
    {
        boss = Spawn(bossPrefab, bossSpawnPoint != null ? bossSpawnPoint : transform);
        bossSpawned = true;
    }

    void OpenDoor()
    {
        cleared = true;
        if (door != null) Destroy(door);
    }
}