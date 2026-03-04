using MoreMountains.Tools;
using MoreMountains.TopDownEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIActionDamageTarget : AIAction
{
    public int Damage;
    public int StaminaDamage;
    public int InvincibilityDuration;
    private Character _character;

    protected override void Awake()
    {
        base.Awake();
        _character = GetComponent<Character>();
    }

    public override void PerformAction()
    {
        DamageTarget();
    }

    public override void OnEnterState()
    {
        base.OnEnterState();
    }

    private void DamageTarget()
    {
        if ((_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Dead)
            || (_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Frozen)
            || _brain.Target == null)
        {
            return;
        }

        Character characterTarget = _brain.Target.GetComponent<Character>();

        //If the target is frozen or dead, they cannot be considered as a target.
        if (characterTarget != null &&
            (characterTarget.ConditionState.CurrentState == CharacterStates.CharacterConditions.Dead
            || characterTarget.ConditionState.CurrentState == CharacterStates.CharacterConditions.Frozen))
        {
            return;
        }

        if (_brain.Target != null && _brain.Target.TryGetComponent<Health>(out var health))
        {
            if(health.CanTakeDamageThisFrame())
            {
                _character?._animator?.SetTrigger("Surprise");
                health.Damage(Damage, gameObject, InvincibilityDuration, InvincibilityDuration, Vector3.zero);

                if (StaminaDamage > 0 && _brain.Target.TryGetComponent<Stamina>(out var stamina))
                {
                    stamina.AdjustStamina(-StaminaDamage);
                }
            }
        }
    }
}
