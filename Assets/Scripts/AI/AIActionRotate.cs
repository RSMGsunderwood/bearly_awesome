using MoreMountains.Tools;
using MoreMountains.TopDownEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIActionRotate : AIAction
{
    [Header("Rotation")]
    public float MinRotationAngle;
    public float MaxRotationAngle;
	public float RotationDelayEnd = 0.5f;
	public float RotationSpeed = 10.0f;

	protected Character _character;

	private Quaternion _initialRotation;

	private float _lastRotationAngleReachedAt;
	private float _rotationAmount = 0;
	private int _rotationSide = 1;

    protected override void Awake()
    {
        base.Awake();
		InitializeRotation();
    }

	protected virtual void InitializeRotation()
	{
		_character = this.gameObject.GetComponentInParent<Character>();
		// initialize the start rotation
		_initialRotation = transform.rotation;
		_lastRotationAngleReachedAt = Time.time;

		MaxRotationAngle = Mathf.Abs(MaxRotationAngle);
		MinRotationAngle = -Mathf.Abs(MinRotationAngle);
	}

	public override void PerformAction()
    {
		Rotate();
    }

	/// <summary>
	/// This method initiates all the required checks and moves the character
	/// </summary>
	protected virtual void Rotate()
	{
		if (_character == null)
		{
			return;
		}

		if ((_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Dead)
			|| (_character.ConditionState.CurrentState == CharacterStates.CharacterConditions.Frozen))
		{
			return;
		}

		if(Time.time - _lastRotationAngleReachedAt < RotationDelayEnd)
        {
			return;
        }

		_rotationAmount += Time.deltaTime * _rotationSide * RotationSpeed;

		if((_rotationAmount >= MaxRotationAngle && _rotationSide > 0) || (_rotationAmount <= MinRotationAngle && _rotationSide < 0))
        {
			_lastRotationAngleReachedAt = Time.time;
			_rotationSide *= -1;
        }

		transform.localRotation = Quaternion.Euler(0, _rotationAmount + _initialRotation.eulerAngles.y, 0);
	}
}
