using MoreMountains.TopDownEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls the player's speed when he becomes exhausted (0 energy)
/// </summary>
public class Exhausted : MonoBehaviour
{
    //  Fields ----------------------------------------
    private CharacterMovement characterMovement;

    [SerializeField] private float slowModifier = 0.5f;

    // Unity Methods ---------------------------------------
    void Start()
    {
        characterMovement = GetComponent<CharacterMovement>();
    }

    // Methods ---------------------------------------
    public void StartExhaustion()
    {
        characterMovement.MovementSpeedMultiplier = slowModifier;
    }

    public void StopExhaustion()
    {
        characterMovement.MovementSpeedMultiplier = 1;
    }
}
