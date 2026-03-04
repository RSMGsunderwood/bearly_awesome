using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace MoreMountains.TopDownEngine
{
    /// <summary>
    /// Coin manager
    /// </summary>
    [AddComponentMenu("TopDown Engine/Items/Food")]
    public class Food : PickableItem
    {
        /// <summary>
        /// Triggered when something collides with the coin
        /// </summary>
        /// <param name="collider">Other.</param>
        protected override void Pick(GameObject picker)
        {
            //Heal player
            Character character = picker.gameObject.MMGetComponentNoAlloc<Character>();
            if ((character != null) && (_character.CharacterType != Character.CharacterTypes.Player))
            {
                return;
            }

            Health characterHealth = picker.gameObject.MMGetComponentNoAlloc<Health>();

            if (characterHealth == null)
            {
                Debug.LogError($"[Food.cs] Player health component missing!");
                return;
            }

            characterHealth.ReceiveHealth(GameManager.Instance.FoodHealAmount, gameObject);
        }
    }
}
