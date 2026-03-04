using UnityEngine;
using MoreMountains.Tools;

namespace MoreMountains.TopDownEngine
{	
	/// <summary>
	/// Add this class to a trigger and it will send your player to the next level
	/// </summary>
	[AddComponentMenu("TopDown Engine/Spawn/Finish Level")]
	public class FinishLevel : ButtonActivated
	{
		[Header("Finish Level")]
		/// the exact name of the level to transition to 
		[Tooltip("the exact name of the level to transition to ")]
		public string LevelName;
		[Tooltip("the exact name of the main menu level")]
		public string MainMenuLevelName;
        [Tooltip("If true, character movement will stop when this is activated.")]
        public bool StopCharacterMovement;

        public GameObject winSplash;
		public GameObject gameIcons;

		/// <summary>
		/// When the button is pressed we start the dialogue
		/// </summary>
		public override void TriggerButtonAction()
		{
			if (!CheckNumberOfUses())
			{
				return;
			}
			base.TriggerButtonAction ();
            winSplash.SetActive (true);
			gameIcons.SetActive (false);

            if (StopCharacterMovement)
            {
                LevelManager.Instance.FreezeCharacters();
                if (ShouldUpdateState && (_characterButtonActivation != null))
                {
                    _characterButtonActivation.GetComponentInParent<Character>().MovementState.ChangeState(CharacterStates.MovementStates.Idle);
                }
            }
            //GoToNextLevel();
        }			

		/// <summary>
		/// Loads the next level
		/// </summary>
		public virtual void GoToNextLevel()
		{
			if (LevelManager.HasInstance)
			{
				LevelManager.Instance.GotoLevel(LevelName);
			}
			else
			{
				MMSceneLoadingManager.LoadScene(LevelName);
			}
		}

		/// <summary>
		/// Load the main menu
		/// </summary>
		public virtual void GoToMainMenu()
        {
			if (LevelManager.HasInstance)
			{
				LevelManager.Instance.GotoLevel(MainMenuLevelName);
			}
			else
			{
				MMSceneLoadingManager.LoadScene(MainMenuLevelName);
			}
		}
	}
}