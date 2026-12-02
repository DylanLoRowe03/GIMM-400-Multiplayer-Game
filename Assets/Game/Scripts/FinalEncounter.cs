
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class FinalEncounter : MonoBehaviour
{
    [Header("Puzzle Requirements")]
    [SerializeField] private ChamberLeverController leverController;

    [Header("Chamber Barricades")]
    [SerializeField] private GameObject leftDebris;
    [SerializeField] private GameObject rightDebris;

    [Header("Vampire Prefab")]
    [SerializeField] private GameObject vampirePrefab;

    [Header("Central Hall")]
    [SerializeField] private Transform[] centralSpawnPoints;
    [SerializeField] private float centralSpawnDelay = 1f;

    [Header("Left Chamber")]
    [SerializeField] private Transform[] leftSpawnPoints;
    [SerializeField] private float leftSpawnDelay = 1f;

    [Header("Right Chamber")]
    [SerializeField] private Transform[] rightSpawnPoints;
    [SerializeField] private float rightSpawnDelay = 1f;

    [Header("Final Ambush")]
    [SerializeField] private Transform[] finalSpawnPoints;
    [SerializeField] private float finalSpawnDelay = 3f;

    private bool leftWaveStarted;
    private bool rightWaveStarted;
    private bool finalWaveStarted;

    private bool centralWaveFinished;
    private bool leftWaveFinished;
    private bool rightWaveFinished;
    private bool finalWaveFinished;

    public bool IsCompleted { get; private set; }

    private void Start()
    {
        if (leftDebris == null ||
            rightDebris == null ||
            leverController == null)
        {
            Debug.LogError("Final encounter references are missing!");
            enabled = false;
            return;
        }

        StartCoroutine(SpawnCentralWave());
    }

    private void Update()
    {
        if (IsCompleted)
            return;

        // Spawn left chamber vampires after debris is burned.
        if (!leftWaveStarted &&
            (leftDebris == null || !leftDebris.activeInHierarchy))
        {
            leftWaveStarted = true;
            StartCoroutine(SpawnLeftWave());
        }

        // Spawn right chamber vampires after debris is burned.
        if (!rightWaveStarted &&
            (rightDebris == null || !rightDebris.activeInHierarchy))
        {
            rightWaveStarted = true;
            StartCoroutine(SpawnRightWave());
        }

        // Start the final ambush after both levers are synchronized.
        if (!finalWaveStarted && leverController.IsCompleted)
        {
            finalWaveStarted = true;
            StartCoroutine(SpawnFinalWave());
        }

        // All four waves must finish spawning before checking victory.
        if (centralWaveFinished &&
            leftWaveFinished &&
            rightWaveFinished &&
            finalWaveFinished)
        {
            CheckRemainingVampires();
        }
    }

    private IEnumerator SpawnCentralWave()
    {
        yield return new WaitForSeconds(centralSpawnDelay);

        centralWaveFinished = SpawnVampires(centralSpawnPoints);

        Debug.Log("Central hall vampire wave triggered!");
    }

    private IEnumerator SpawnLeftWave()
    {
        yield return new WaitForSeconds(leftSpawnDelay);

        leftWaveFinished = SpawnVampires(leftSpawnPoints);

        Debug.Log("Left chamber vampire wave triggered!");
    }

    private IEnumerator SpawnRightWave()
    {
        yield return new WaitForSeconds(rightSpawnDelay);

        rightWaveFinished = SpawnVampires(rightSpawnPoints);

        Debug.Log("Right chamber vampire wave triggered!");
    }

    private IEnumerator SpawnFinalWave()
    {
        Debug.Log("FINAL VAMPIRE AMBUSH INCOMING!");

        yield return new WaitForSeconds(finalSpawnDelay);

        finalWaveFinished = SpawnVampires(finalSpawnPoints);

        Debug.Log("Final vampire wave triggered!");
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
                Debug.LogError(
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

        IsCompleted = true;

        Debug.Log("ROOM03 ENCOUNTER COMPLETED!");
    }
}
