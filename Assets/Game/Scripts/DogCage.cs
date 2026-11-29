using UnityEngine;
using UnityEngine.AI;

public class DogCage : MonoBehaviour
{
    [Header("Puzzle")]
    [SerializeField] private CombinationLock combinationLock;

    [Header("Cage Visuals")]
    [SerializeField] private GameObject cageVisual;
    [SerializeField] private GameObject openedCageVisual;

    [Header("Dog")]
    [SerializeField] private GameObject dog;
    [SerializeField] private Transform dogReleasePoint;

    private bool isOpened;

    public bool IsOpened => isOpened;

    private void Start()
    {
        if (dog != null)
            dog.SetActive(false);

        if (cageVisual != null)
            cageVisual.SetActive(true);

        if (openedCageVisual != null)
            openedCageVisual.SetActive(false);
    }

    private void Update()
    {
        if (!isOpened &&
            combinationLock != null &&
            combinationLock.IsSolved)
        {
            OpenCage();
        }
    }

    public void OpenCage()
    {
        if (isOpened || dog == null || dogReleasePoint == null)
            return;

        NavMeshHit hit;

        if (!NavMesh.SamplePosition(
            dogReleasePoint.position,
            out hit,
            2f,
            NavMesh.AllAreas))
        {
            Debug.LogWarning("No NavMesh found at dog release point!");
            return;
        }

        isOpened = true;

        dog.transform.position = hit.position;
        dog.SetActive(true);

        if (openedCageVisual != null)
        {
            if (cageVisual != null)
                cageVisual.SetActive(false);

            openedCageVisual.SetActive(true);
        }
        else if (cageVisual != null)
        {
            cageVisual.transform.localScale *= 0.75f;
        }

        Debug.Log("Dog rescued!");
    }
}