using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class VampireEncounter : MonoBehaviour
{
    [Header("Encounter Trigger")]
    [SerializeField] private DogCage dogCage;
    [SerializeField] private float spawnDelay = 3f;

    [Header("Vampire Spawning")]
    [SerializeField] private GameObject vampirePrefab;
    [SerializeField] private Transform[] spawnPoints;

    private List<EnemyHealth> spawnedVampires =
        new List<EnemyHealth>();

    private bool encounterStarted;
    private bool spawningFinished;

    public bool IsCompleted { get; private set; }

    private void Update()
    {
        if (!encounterStarted &&
            dogCage != null &&
            dogCage.IsOpened)
        {
            StartEncounter();
        }

        if (spawningFinished && !IsCompleted)
        {
            CheckRemainingVampires();
        }
    }

    public void StartEncounter()
    {
        if (encounterStarted)
            return;

        encounterStarted = true;

        StartCoroutine(SpawnVampires());
    }

    private IEnumerator SpawnVampires()
    {
        yield return new WaitForSeconds(spawnDelay);

        if (vampirePrefab == null ||
            spawnPoints.Length == 0)
        {
            Debug.LogError("Encounter is missing prefab or spawn points!");
            yield break;
        }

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
                    spawnPoint.rotation
                );

                EnemyHealth health =
                    vampire.GetComponent<EnemyHealth>();

                if (health != null)
                {
                    spawnedVampires.Add(health);
                }
                else
                {
                    Debug.LogError("Vampire is missing EnemyHealth!");
                    Destroy(vampire);
                }
            }
            else
            {
                Debug.LogWarning(
                    "No NavMesh found at " + spawnPoint.name
                );
            }
        }

        if (spawnedVampires.Count != spawnPoints.Length)
        {
            Debug.LogError("Not all encounter vampires spawned!");
            yield break;
        }

        spawningFinished = true;

        Debug.Log("Vampire ambush started!");
    }

    private void CheckRemainingVampires()
    {
        foreach (EnemyHealth vampire in spawnedVampires)
        {
            if (vampire != null && !vampire.IsDead)
                return;
        }

        IsCompleted = true;

        Debug.Log("All encounter vampires defeated!");
    }
}