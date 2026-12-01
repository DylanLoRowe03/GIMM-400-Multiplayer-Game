using UnityEngine;
using System.Collections;

public class MatchesAbility : MonoBehaviour
{
    [Header("Match Settings")]
    [SerializeField] private Light matchLight;
    [SerializeField] private float drainRate = 25f;
    [SerializeField] private float rechargeRate = 10f;

    [Header("Strike Settings")]
    [SerializeField] private float strikeDelay = 0.5f;
    [SerializeField] private float maxSuccessChance = 0.95f;
    [SerializeField] private float minSuccessChance = 0.15f;

    [Header("Strike Recovery")]
    [SerializeField] private float chancePenalty = 0.20f;
    [SerializeField] private float recoveryRate = 0.05f;

    [Header("Vampire Attack")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackCooldown = 0.75f;

    private float nextAttackTime;

    private PlayerLightResource resource;

    private bool isBurning;
    private bool isStriking;

    private float currentSuccessChance;

    public bool IsBurning => isBurning;

    private void Awake()
    {
        resource = GetComponent<PlayerLightResource>();

        currentSuccessChance = maxSuccessChance;

        if (matchLight != null)
        {
            matchLight.enabled = false;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        isBurning = false;
        isStriking = false;

        if (matchLight != null)
        {
            matchLight.enabled = false;
        }
    }

    private void Update()
    {
        if (resource == null)
            return;

        if (isBurning)
        {
            resource.UseResource(drainRate * Time.deltaTime);

            if (resource.CurrentResource <= 0f)
            {
                ExtinguishMatch();
            }
        }
        else if (!isStriking)
        {
            resource.RestoreResource(
                rechargeRate * Time.deltaTime
            );
        }

        if (!isStriking)
        {
            currentSuccessChance = Mathf.MoveTowards(
                currentSuccessChance,
                maxSuccessChance,
                recoveryRate * Time.deltaTime
            );
        }
    }

    public void StrikeMatch()
    {
        if (isBurning || isStriking)
            return;

        if (resource == null ||
            resource.CurrentResource <= 0f)
        {
            Debug.Log("Cannot strike: Light Meter is empty!");
            return;
        }

        StartCoroutine(StrikeRoutine());
    }

    private IEnumerator StrikeRoutine()
    {
        isStriking = true;

        Debug.Log("Attempting to strike a match...");

        yield return new WaitForSeconds(strikeDelay);

        float chanceForThisAttempt = currentSuccessChance;

        currentSuccessChance = Mathf.Max(
            minSuccessChance,
            currentSuccessChance - chancePenalty
        );

        float roll = Random.value;

        if (roll <= chanceForThisAttempt)
        {
            isBurning = true;

            if (matchLight != null)
            {
                matchLight.enabled = true;
            }

            Debug.Log(
                "Match successfully lit! Chance: " +
                (chanceForThisAttempt * 100f) + "%"
            );
        }
        else
        {
            Debug.Log(
                "Match failed! Chance: " +
                (chanceForThisAttempt * 100f) + "%"
            );
        }

        isStriking = false;
    }

    private void ExtinguishMatch()
    {
        isBurning = false;

        if (matchLight != null)
        {
            matchLight.enabled = false;
        }

        Debug.Log("Match burned out!");
    }

    public bool TryIgnite()
    {
        float igniteRange = 2f;

        IgnitableObject[] objects =
            FindObjectsByType<IgnitableObject>(
                FindObjectsSortMode.None
            );

        IgnitableObject closestObject = null;
        float closestDistance = igniteRange;

        foreach (IgnitableObject obj in objects)
        {
            // Ignore lit objects that cannot be extinguished.
            if (obj.IsLit && !obj.CanExtinguish)
                continue;

            // A burning match is required to ignite.
            if (!obj.IsLit && !isBurning)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                obj.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestObject = obj;
            }
        }

        if (closestObject == null)
            return false;

        // Extinguish an already lit ritual candle.
        if (closestObject.IsLit)
        {
            closestObject.Extinguish();
            return true;
        }

        // Otherwise, ignite the object.
        closestObject.Ignite();

        Debug.Log("Successfully ignited an object!");

        return true;
    }

    public void TryAttackVampire()
    {
        if (!isBurning)
        {
            Debug.Log("Cannot attack: No burning match!");
            return;
        }

        if (Time.time < nextAttackTime)
            return;

        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        EnemyHealth closestEnemy = null;
        float closestDistance = attackRange;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy.IsDead)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
        {
            closestEnemy.TakeDamage(attackDamage);

            nextAttackTime = Time.time + attackCooldown;

            Debug.Log("Vampire attacked with burning match!");
        }
    }
}