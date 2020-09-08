using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace com.lvinagre.utils
{
    /// <summary>
    /// Loading Level auxiliary class.
    /// Handles level loading in different ways.
    /// </summary>
    public class LevelLoader : MonoBehaviour
    {
        /// Time to delay loading levels.
        public const int loadingDelay = 3;

        /// <summary>
        /// Loads a given level.
        /// </summary>
        /// <returns>Loads the level.</returns>
        /// <param name="levelName">Level name to be loaded.</param>
        public static IEnumerator LoadLevel(string levelName)
        {
            SceneManager.LoadScene(levelName);
            yield return null;
        }

        /// <summary>
        /// Loads a given level with delay.
        /// </summary>
        /// <returns>Loads the level after the given delay.</returns>
        /// <param name="levelName">Level name to be loaded.</param>
        /// <param name="delay">Delay to wait for.</param>
        public static IEnumerator LoadLevel(string levelName, int delay)
        {
            yield return new WaitForSeconds(delay);
            SceneManager.LoadScene(levelName);
        }
    }
}
