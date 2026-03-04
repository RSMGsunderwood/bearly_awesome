using MoreMountains.Tools;
using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    [AddComponentMenu("TopDown Engine/Character/AI/Actions/AIActionCharge")]
    public class AIActionCharge : AIAction
    {
        public GameObject ChargeHurtbox;
        public bool OnlyRunOnce = true;
        protected Character _character;
        protected CharacterMovement _characterMovement;
        protected Animator _characterAnimator;

        protected bool _alreadyRan = false;

        protected override void Awake()
        {
            base.Awake();
            InitializeCharge();
        }

        protected virtual void InitializeCharge()
        {
            ChargeHurtbox.SetActive(false);
            _character = this.gameObject.GetComponentInParent<Character>();
            _characterMovement = _character?.FindAbility<CharacterMovement>();
            _characterAnimator = _character._animator;
        }

        public override void Initialization()
        {
            if (!ShouldInitialize) return;
            base.Initialization();
            _alreadyRan = false;
        }

        public override void PerformAction()
        {
            if (OnlyRunOnce && _alreadyRan)
            {
                return;
            }

            Charge();
        }

        private void Charge()
        {
            if ((_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Dead)
                || (_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Frozen))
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

            _alreadyRan = true;
            Vector3 targetPos = _brain.Target.position;
            Vector3 chargeVector = (targetPos - transform.position).normalized;
            ChargeHurtbox.SetActive(true);

            _characterMovement.SetContextSpeedMultiplier(3f);
            _characterMovement.SetHorizontalMovement(chargeVector.x);
            _characterMovement.SetVerticalMovement(chargeVector.z);
        }

        public override void OnEnterState()
        {
            base.OnEnterState();
            _alreadyRan = false;
        }

        public override void OnExitState()
        {
            base.OnExitState();
            _characterMovement.SetContextSpeedMultiplier(1f);
            _characterMovement.SetHorizontalMovement(0);
            _characterMovement.SetVerticalMovement(0);
            ChargeHurtbox.SetActive(false);
        }
    }
}