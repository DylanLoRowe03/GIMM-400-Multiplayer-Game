
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(IgnitableObject))]
public class BurnableDebris : MonoBehaviour
{
    [Header("Burn Settings")]
    [SerializeField] private float burnDuration = 3f;

    [Header("Burn Visuals")]
    [SerializeField] private Animator burnAnimator;
    [SerializeField] private Light burnLight;

    private IgnitableObject ignitable;
    private bool isBurning;

    private void Awake()
    {
        ignitable = GetComponent<IgnitableObject>();

        if (burnAnimator != null)
            burnAnimator.enabled = false;

        if (burnLight != null)
            burnLight.enabled = false;
    }

    private void Update()
    {
        if (!isBurning && ignitable.IsLit)
        {
            StartCoroutine(BurnAway());
        }
    }

    private IEnumerator BurnAway()
    {
        isBurning = true;

        Debug.Log(gameObject.name + " is burning!");

        if (burnAnimator != null)
            burnAnimator.enabled = true;

        if (burnLight != null)
            burnLight.enabled = true;

        yield return new WaitForSeconds(burnDuration);

        if (burnLight != null)
            burnLight.enabled = false;

        Debug.Log(gameObject.name + " burned away!");

        Destroy(gameObject);
    }
}
