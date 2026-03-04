using MoreMountains.TopDownEngine;
using UnityEngine;
using UnityEngine.Events;

public class SquashableEnemy : MonoBehaviour
{
    //  Fields ----------------------------------------
    [SerializeField] private Health health;
    [SerializeField] private float flickerDuration = 1.0f;
    [SerializeField] private float invicibilityDuration = 1.0f;
    [SerializeField] private bool noDamage = false;
    [SerializeField] private UnityEvent squashEvents;
    // Unity Methods ----------------------------------

    // Methods ----------------------------------------
    public void TakeDamage(float value, GameObject instigator)
    {
        if (!noDamage)
        {
            health.Damage(value, instigator, flickerDuration, invicibilityDuration, Vector3.zero);
        }

        squashEvents.Invoke();
    }
}
