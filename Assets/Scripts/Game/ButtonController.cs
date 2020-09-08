using com.lvinagre.utils;
using UnityEngine;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Button controller.
    /// Control click from UI buttons.
    /// </summary>
    public class ButtonController : MonoBehaviour
    {
        /// <summary>
        /// Reference to the Audio Controller.
        /// </summary>
        AudioController audioController;

        // Get objects references.
        private void Awake()
        {
            audioController = audioController = GameObject.Find("AudioManager").GetComponent<AudioController>();
        }

        /// <summary>
        /// Loads a level with loading and delay.
        /// </summary>
        /// <param name="level">Level to load.</param>
        public void LoadLevelWithLoadingAndDelay(string level)
        {
            PlayClickSound();
            GameObject.Find("LoadingCanvas").GetComponent<Canvas>().enabled = true;
            StartCoroutine(LevelLoader.LoadLevel(level, LevelLoader.loadingDelay));
        }

        /// <summary>
        /// Play click sound.
        /// </summary>
        public void PlayClickSound()
        {
            audioController.PlaySound(audioController.buttonClick, true);
        }
    }
}
