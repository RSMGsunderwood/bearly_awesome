using MoreMountains.TopDownEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.TextCore.Text;
using Character = MoreMountains.TopDownEngine.Character;

/// <summary>
/// Controls the player's stamina
/// </summary>
public class Stamina : MonoBehaviour
{
    //  Fields ----------------------------------------
    private Character character;

    [Header("Stamina")]
    [SerializeField] private float maximumStamina;
    private float currentStamina;
    private float oldStamina;

    [Header("Stamina Regerenation")]
    [SerializeField] private float regenIdle;
    [SerializeField] private float regenWalking;
    [SerializeField] private float regenDelay;
    private float regenDelayCounter;

    [Header("Stamina Consumption")]
    [SerializeField] private float consumptionRunning;
    [SerializeField] private float comsumptionOnJump;

    //  Events ----------------------------------------

    [Header("Events")]
    [SerializeField] private UnityEvent onConsumedAllStamina;
    [SerializeField] private UnityEvent onRegenedAllStamina;

    [SerializeField][Range(0f, 1f)] private float percentageStaminaToTrigger = 0.15f;
    private float partialStamina;
    [SerializeField] private UnityEvent onRegenedPartialStamina;
    
    // Unity Methods ---------------------------------------
    void Start()
    {
        character = GetComponent<Character>();

        ResetStamina();
    }

    void Update()
    {
        //Change Stamina based on Movement State
        switch (character.MovementState.CurrentState)
        {
            case CharacterStates.MovementStates.Idle:

                UpdateStamina(regenIdle);

                break;

            case CharacterStates.MovementStates.Walking:

                UpdateStamina(regenWalking);

                break;

            case CharacterStates.MovementStates.Running:

                UpdateStamina(-consumptionRunning);

                break;

            default:

                break;
        }
    }

    // Methods ---------------------------------------

    public void ResetStamina()
    {
        currentStamina = maximumStamina;
        oldStamina = maximumStamina;
        partialStamina = maximumStamina * percentageStaminaToTrigger;

        if (GUIManager.HasInstance && character != null)
        {
            GUIManager.Instance.UpdateStaminaBar(currentStamina, 0f, maximumStamina, character.PlayerID);
        }
    }

    private void UpdateStamina(float value, bool multiplyByDeltaTime = true)
    {
        if(value <= 0)
        {
            regenDelayCounter = 0;
        }
        else
        {
            if(regenDelayCounter < regenDelay)
            {
                regenDelayCounter += Time.deltaTime;
                return;
            }
        }

        if(multiplyByDeltaTime)
        {
            value *= Time.deltaTime;
        }

        currentStamina += value;

        //Detect max Stamina
        if (currentStamina >= maximumStamina)
        {
            currentStamina = maximumStamina;

            if(oldStamina < maximumStamina)
                onRegenedAllStamina.Invoke();
        }

        //Detect min Stamina
        if(currentStamina <= 0)
        {
            currentStamina = 0;

            if (oldStamina > currentStamina)
                onConsumedAllStamina.Invoke();
        }

        //Detect when stamina regens over the partial threshold
        if(currentStamina >= partialStamina && oldStamina < partialStamina)
        {
            onRegenedPartialStamina.Invoke();
        }

        if (GUIManager.HasInstance)
        {
            GUIManager.Instance.UpdateStaminaBar(currentStamina, 0f, maximumStamina, character.PlayerID);
        }

        oldStamina = currentStamina;
    }

    public void AdjustStamina(float value)
    {
        UpdateStamina(value, false);
    }

    public void Jump()
    {
        UpdateStamina(-comsumptionOnJump, false);
    }
}
