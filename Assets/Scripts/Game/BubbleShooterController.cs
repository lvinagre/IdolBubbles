using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Bubble shooter controller.
    /// Manages bubbles and shooting during the game.
    /// </summary>
    public class BubbleShooterController : MonoBehaviour
    {
        /// <summary>
        /// Angular limit to shoot the bubbles.
        /// </summary>
        public const int ANGULAR_LIMIT = 60;

        /// <summary>
        /// Size for the bubble pool.
        /// </summary>
        const int BUBBLE_POOL_SIZER = 5;

        /// <summary>
        /// Interval between player's bubble shoots.
        /// </summary>
        const float SHOOTING_INTERVAL = 2.0f;

        /// <summary>
        /// Speed to shoot the bubble.
        /// </summary>
        const float SHOOTING_SPEED = 250f;

        /// <summary>
        /// Reference to the Game Controller.
        /// </summary>
        GameController gameController;

        /// <summary>
        /// Reference to the GameCanvas.
        /// </summary>
        GameObject gameCanvas;

        /// <summary>
        /// Timer to control bubble shooting against SHOOTING_INTERVAL.
        /// </summary>
        float shootingTimer = 0f;

        /// <summary>
        /// List of references to game bubbles Prefabs.
        /// </summary>
        [SerializeField]
        List<GameObject> bubbleTemplates;

        /// <summary>
        /// List/pool of game bubbles.
        /// </summary>
        List<GameObject> bubblePool = new List<GameObject>();

        /// <summary>
        /// Reference to the shooter itself (the script is attached to a wrapper object).
        /// </summary>
        [SerializeField]
        GameObject shooter;

        private void Awake()
        {
            // Get in-game object references.
            gameController = GameObject.Find("GameController").GetComponent<GameController>();
            gameCanvas = GameObject.Find("GameCanvas");

            // Instantiate bubbles' pool.
            foreach (GameObject bubbleTemplate in bubbleTemplates)
            {
                var objPool = 0;

                if (bubbleTemplate.tag == GameController.IdolTags.GodLove.ToString()) { objPool = 3; } else { objPool = BUBBLE_POOL_SIZER; }

                for (var i = 0; i < objPool; i++)
                {
                    var go = GameObject.Instantiate(bubbleTemplate);
                    go.SetActive(false);
                    bubblePool.Add(go);
                }
            }
        }

        // Destroy the bubble pool when this is destroyed.
        private void OnDestroy()
        {
            foreach (GameObject bubble in bubblePool)
            {
                Destroy(bubble);
            }
        }

        private void Update()
        {
            // Enable stuff only if the game is ready to be played.
            if (gameController.gameReady && !gameController.gameEnded)
            {
                // Check shooter for bubble.
                if (shooter.transform.childCount < 1)
                {
                    // If the shooter has no bubble and
                    // the interval has passed, get a new bubble.
                    if (shootingTimer >= SHOOTING_INTERVAL)
                    {
                        GetBubble();
                        shootingTimer = 0f;
                    }
                    else
                    {
                        shootingTimer += Time.deltaTime;
                    }
                }
                // If the shooter is set, check for player events.
                else
                {
                    // No reason to keep timer up if a bubble is there.
                    shootingTimer = 0f;

                    // update the bubble reference.
                    var currentBubble = shooter.transform.GetChild(0);

                    // Handle screen touches.
                    if (Input.touchCount > 0)
                    {
                        Touch touch = Input.GetTouch(0);
                        Vector3 touchPosition;

                        switch (touch.phase)
                        {
                            // Rotate the bubble if the user is holding the touch on the screen.
                            // Rotates the bubble to face left/right considering the touch position
                            // and the ANGULAR_LIMIT.
                            case TouchPhase.Moved:
                                touchPosition = touch.position;
                                currentBubble.eulerAngles = new Vector3(0, 0, (Camera.main.ScreenToViewportPoint(touchPosition).x * 2 * ANGULAR_LIMIT) - ANGULAR_LIMIT);
                                break;

                            // Throws the bubble into game when user lifts the touch using SHOOTING_SPEED.
                            case TouchPhase.Ended:
                                ShootBubble(currentBubble);
                                break;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Get a bubble from bubblePool and put it into the shooter.
        /// </summary>
        void GetBubble()
        {
            var bubble = bubblePool.Where(go => go.activeSelf == false).ElementAt(Random.Range(0, bubblePool.Where(go => go.activeSelf == false).Count() - 1));
            bubble.transform.SetParent(shooter.transform);
            bubble.transform.localScale = Vector3.one;
            bubble.transform.position = shooter.transform.position;
            bubble.transform.rotation = shooter.transform.rotation;
            bubble.SetActive(true);
        }

        /// <summary>
        /// Get a specific bubble from bubblePool and put it into the shooter.
        /// </summary>
        public Transform GetBubble(string tag)
        {
            var bubble = bubblePool.Where(go => go.activeSelf == false && go.tag == tag).FirstOrDefault();
            bubble.transform.SetParent(shooter.transform);
            bubble.transform.localScale = Vector3.one;
            bubble.transform.position = shooter.transform.position;
            bubble.transform.rotation = shooter.transform.rotation;
            bubble.SetActive(true);
            return bubble.transform;
        }

        /// <summary>
        /// Reset a bubble into the pool.
        /// </summary>
        public static void ResetBubble(GameObject bubble)
        {
            bubble.transform.SetParent(null);
            bubble.GetComponent<CircleCollider2D>().enabled = false;
            foreach (FixedJoint2D fj in bubble.GetComponents<FixedJoint2D>()) { Destroy(fj); };
            bubble.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
            bubble.SetActive(false);
        }

        /// <summary>
        /// Shoot the bubble into game.
        /// </summary>
        public void ShootBubble(Transform bubble)
        {
            bubble.GetComponent<Rigidbody2D>().AddForce(bubble.up * SHOOTING_SPEED);
            bubble.SetParent(gameCanvas.transform);
        }
    }
}