using UnityEngine;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Bubble controller class.
    /// Controls idol bubbles behaviour in game.
    /// </summary>
    public class BubbleController : MonoBehaviour
    {
        const float IMPACT_FORCE = 2.5f;

        [SerializeField]
        GameObject explosionPrefab;

        /// <summary>
        /// Reference to the Game Controller.
        /// </summary>
        GameController gameController;

        /// <summary>
        /// Reference to the Audio Controller.
        /// </summary>
        AudioController audioController;

        // Get objects references.
        private void Awake()
        {
            audioController = audioController = GameObject.Find("AudioManager").GetComponent<AudioController>();
            gameController = GameObject.Find("GameController").GetComponent<GameController>();
        }

        // Clean lasting FixedJoints
        private void OnEnable()
        {
            foreach (FixedJoint2D fj in GetComponents<FixedJoint2D>()) { Destroy(fj); }
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            // Handles impact with same type bubbles.
            if (gameObject.tag == other.transform.tag)
            {
                gameObject.AddComponent<FixedJoint2D>().connectedBody = other.transform.GetComponent<Rigidbody2D>();
                audioController.PlaySound(audioController.bubbleAttach, true);
                if (!gameController.gameEnded)
                    CheckBubbleChain();
            }
            // If bubbles get offscreen, just reset them.
            else if (other.gameObject.name == "Resetter")
            {
                BubbleShooterController.ResetBubble(gameObject);
            }
            // Bubble collided with common objects
            // e.g. other bubbles (not same type), screen limits etc.
            else
            {
                gameObject.GetComponent<Rigidbody2D>().velocity = gameObject.GetComponent<Rigidbody2D>().velocity.normalized * 3;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            // Enable the bubble once it is in the game area.
            if (other.gameObject.tag == "Finish")
                gameObject.GetComponent<CircleCollider2D>().enabled = true;
        }

        /// <summary>
        /// Check if there are enough bubbles in a chain
        /// to explode them.
        /// </summary>
        private void CheckBubbleChain()
        {
            var fjs = GetComponents<FixedJoint2D>();
            // There are 3 bubble connected.
            if (fjs.Length > 1)
            {
                foreach (FixedJoint2D fj in fjs)
                {
                    GameObject.Instantiate(explosionPrefab, fj.connectedBody.transform.position, Quaternion.identity);
                    BubbleShooterController.ResetBubble(fj.connectedBody.gameObject);
                }
                GameObject.Instantiate(explosionPrefab, gameObject.transform.position, Quaternion.identity);
                audioController.PlaySound(audioController.bubbleExplode, true);
                BubbleShooterController.ResetBubble(gameObject);
                gameController.playerScore += 1;
                gameController.finishTimer = GameController.FINISH_TIMER_LIMIT;
            }
        }
    }
}