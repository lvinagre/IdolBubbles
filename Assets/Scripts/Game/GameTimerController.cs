using UnityEngine;
using UnityEngine.UI;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Game Timer Controller class.
    /// Keeps game timer data on UI updated.
    /// </summary>
    public class GameTimerController : MonoBehaviour
    {
        /// <summary>
        /// GameController reference
        /// </summary>
        GameController gameController;

        /// <summary>
        /// Fill the Game Controller reference.
        /// </summary>
        void Awake()
        {
            gameController = GameObject.Find("GameController").GetComponent<GameController>();
        }
        void Update()
        {
            if (!gameController.gameEnded)
            {
                GetComponent<Text>().text = ((int)gameController.finishTimer).ToString();
            }
        }
    }
}
