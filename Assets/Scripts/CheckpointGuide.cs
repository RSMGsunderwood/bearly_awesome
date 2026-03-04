using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointGuide : MonoBehaviour
{
    public Animator chickAnimator;

    public void SetTalking()
    {
        chickAnimator.SetBool("Talking", true);
    }

    public void SetIdle()
    {
        chickAnimator.SetBool("Talking", false);
    }
}
