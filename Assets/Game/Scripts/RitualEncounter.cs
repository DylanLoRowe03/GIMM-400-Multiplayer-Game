using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class RitualEncounter : MonoBehaviour
{
    [Header("Ritual Requirement")]
    [SerializeField] private RitualMechanism ritualMechanism;

    [Header("Vampire Prefab")]
    [SerializeField] private GameObject vampirePrefab;

    [Header("Initial Vampires")]
    [SerializeField] private Transform[] initialSpawnPoints;
    [SerializeField] private float initialSpawnDelay = 1f;

    [Header("Ritual Ambush")]
    [SerializeField] private Transform[] ambushSpawnPoints;
    [SerializeField] private float ambushSpawnDelay = 3f;

    private bool initialSpawningFinished;
    private bool ambushStarted;
    private bool ambushSpawningFinished;
    private bool isCompleted;

    public bool IsCompleted => isCompleted;

    private void Start()
    {
        StartCoroutine(SpawnInitialVampires());
    }

    private void Update()
    {
        if (initialSpawningFinished &&
            !ambushStarted &&
            ritualMechanism != null &&
            ritualMechanism.IsCompleted)
        {
            ambushStarted = true;

            StartCoroutine(SpawnAmbushVampires());
        }

        if (ambushSpawningFinished && !isCompleted)
        {
            CheckRemainingVampires();
        }
    }

    private IEnumerator SpawnInitialVampires()
    {
        yield return new WaitForSeconds(initialSpawnDelay);

        initialSpawningFinished =
            SpawnVampires(initialSpawnPoints);

        if (initialSpawningFinished)
        {
            Debug.Log("Room02 initial vampires spawned!");
        }
    }

    private IEnumerator SpawnAmbushVampires()
    {
        Debug.Log("Ritual ambush incoming!");

        yield return new WaitForSeconds(ambushSpawnDelay);

        ambushSpawningFinished =
            SpawnVampires(ambushSpawnPoints);

        if (ambushSpawningFinished)
        {
            Debug.Log("Ritual ambush started!");
        }
    }

    private bool SpawnVampires(Transform[] spawnPoints)
    {
        if (vampirePrefab == null ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
        {
            Debug.LogError("Missing vampire prefab or spawn points!");
            return false;
        }

        int spawnedCount = 0;

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                continue;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                spawnPoint.position,
                out hit,
                2f,
                NavMesh.AllAreas))
            {
                GameObject vampire = Instantiate(
                    vampirePrefab,
                    hit.position,
                    spawnPoint.rotation,
                    transform
                );

                if (vampire.GetComponent<EnemyHealth>() == null)
                {
                    Debug.LogError("Vampire is missing EnemyHealth!");
                    Destroy(vampire);
                    continue;
                }

                spawnedCount++;
            }
            else
            {
                Debug.LogWarning(
                    "No NavMesh found at " + spawnPoint.name
                );
            }
        }

        return spawnedCount == spawnPoints.Length;
    }

    private void CheckRemainingVampires()
    {
        EnemyHealth[] vampires =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        foreach (EnemyHealth vampire in vampires)
        {
            if (!vampire.IsDead)
                return;
        }

        isCompleted = true;

        Debug.Log("ROOM02 ENCOUNTER COMPLETED!");
    }
}