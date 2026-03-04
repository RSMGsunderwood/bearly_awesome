using MoreMountains.Tools;
using MoreMountains.TopDownEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIActionKillTarget : AIAction
{
    private bool _canKill = false;
    private Character _character;

    protected override void Awake()
    {
        base.Awake();
        _character = GetComponent<Character>();
    }

    public override void PerformAction()
    {
        KillTarget();
    }

    public override void OnEnterState()
    {
        base.OnEnterState();
        _canKill = true;
    }

    private void KillTarget()
    {
        if (_canKill && _brain.Target != null && _brain.Target.TryGetComponent<Health>(out var health))
        {
            _character?._animator?.SetTrigger("Surprise");
            health.Kill();
            _canKill = false;
        }
    }
}
