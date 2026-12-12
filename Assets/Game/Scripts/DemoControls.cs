
using UnityEngine;
using UnityEngine.InputSystem;

public class DemoControls : MonoBehaviour
{
    [SerializeField] private bool enableDemoControls = true;

    private void Update()
    {
        if (!enableDemoControls)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            KillAllVampires();
        }
    }

    private void KillAllVampires()
    {
        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        int killed = 0;

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy.IsDead)
                continue;

            enemy.TakeDamage(999999);
            killed++;
        }

        Debug.Log("Demo Controls: Killed " + killed + " vampires.");
    }
}
