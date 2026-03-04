using MoreMountains.TopDownEngine;
using UnityEngine;
using static MoreMountains.TopDownEngine.CharacterStates;

public class CharacterSquash : MonoBehaviour
{
    //  Fields ----------------------------------------
    private MovementStates state = MovementStates.Falling;

    private TopDownController3D controller3D;
    private CharacterJump3D jump3D;

    private bool squashed;
    [SerializeField] private float squashCooldown = 0.1f;
    [SerializeField] private ParticleSystem damageParticles;
    [SerializeField] private float damage = 10f;

    // Unity Methods ---------------------------------------
    void Start()
    {
        controller3D = GetComponent<TopDownController3D>();
        jump3D = GetComponent<CharacterJump3D>();

        squashed = false;
    }

    private void OnTriggerStay(Collider other)
    {
        SquashableEnemy sqe = other.GetComponent<SquashableEnemy>();

        if (sqe && controller3D.Velocity.y < -1)
        {
            if (!squashed)
            {
                jump3D.NumberOfJumpsLeft++;
                jump3D.JumpStart();
                squashed = true;

                sqe.TakeDamage(damage,this.gameObject);
                damageParticles.Play();

                Invoke("SquashedTrue", squashCooldown);
            }
        } 
    }

    // Methods ---------------------------------------

    private void SquashedTrue()
    {
        squashed = false;
    }
}
