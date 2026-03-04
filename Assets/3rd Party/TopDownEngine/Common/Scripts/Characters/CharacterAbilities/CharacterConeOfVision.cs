using UnityEngine;
using System.Collections;
using MoreMountains.Tools;
using MoreMountains.InventoryEngine;
using System.Collections.Generic;

namespace MoreMountains.TopDownEngine
{
	/// <summary>
	/// An ability that casts a cone of vision around the character.
	/// </summary>
	[RequireComponent(typeof(MMConeOfVision))]
	[AddComponentMenu("TopDown Engine/Character/Abilities/Character Cone of Vision")]
	public class CharacterConeOfVision : TopDownMonoBehaviour
	{
		protected MMConeOfVision[] _conesOfVision;
		protected CharacterOrientation3D _characterOrientation;

		/// <summary>
		/// On awake, we grab our components
		/// </summary>
		protected virtual void Awake()
		{
			_characterOrientation = this.gameObject.GetComponentInParent<CharacterOrientation3D>();
			_conesOfVision = this.gameObject.GetComponents<MMConeOfVision>();
		}

		/// <summary>
		/// On update, we update our cone of vision
		/// </summary>
		protected virtual void Update()
		{
			UpdateDirection();   
		}

		/// <summary>
		/// Sends the character orientation's angle to the cone of vision
		/// </summary>
		protected virtual void UpdateDirection()
		{
			if (_characterOrientation == null)
			{
				for(var i = 0; i < _conesOfVision.Length; i++)
                {
					_conesOfVision[i].SetDirectionAndAngles(this.transform.forward, this.transform.eulerAngles);
				}          
			}
			else
			{
				for (var i = 0; i < _conesOfVision.Length; i++)
				{
					_conesOfVision[i].SetDirectionAndAngles(_characterOrientation.ModelDirection, _characterOrientation.ModelAngles);
				}
			}
		}
	}
}