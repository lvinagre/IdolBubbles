using System.Collections;
using UnityEngine;
using com.lvinagre.utils;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Bootstrap controller class.
    /// Controls game initialization.
    /// </summary>
    public class BootstrapController : MonoBehaviour
    {
        /// <summary>
        /// Set up initial loading.
        /// </summary>
        void Start()
        {
            StartCoroutine(BootstrapGame());
        }

        /// <summary>
        /// Bootstrap Game.
        /// </summary>
        IEnumerator BootstrapGame()
        {
            yield return new WaitForSecondsRealtime(LevelLoader.loadingDelay);
            GetComponent<Canvas>().enabled = false;
            Destroy(this);
        }
    }
}
