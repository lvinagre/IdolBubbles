using UnityEngine;
using UnityEngine.UI;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Scoreboard Controller class.
    /// Keeps scoreboard data on UI updated.
    /// </summary>
    public class ScoreboardController : MonoBehaviour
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
                GetComponent<Text>().text = gameController.playerScore.ToString();
            }
        }
    }
}
