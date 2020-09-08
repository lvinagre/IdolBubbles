using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Game controller.
    /// Controls all game logic.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        /// <summary>
        /// Interval to check for finishing game
        /// </summary>
        public const float FINISH_TIMER_LIMIT = 10.0f;

        /// <summary>
        /// Game flow controller - Game ready?
        /// </summary>
        public bool gameReady = false;

        /// <summary>
        /// Game flow controller - Game ended?
        /// </summary>
        public bool gameEnded = false;

        /// <summary>
        /// Interval checker to finish game
        /// </summary>
        public float finishTimer = FINISH_TIMER_LIMIT;

        /// <summary>
        /// Dictionary to store idol percentages
        /// </summary>
        public Dictionary<string, float> idolPercentages = new Dictionary<string, float>();

        /// <summary>
        /// Enum for Idol bubble tags.
        /// </summary>
        public enum IdolTags { Debauchery = 0, FakeGods, GodLove, MaterialWealth, Selfishness }

        /// <summary>
        /// The loading delay for loading levels.
        /// </summary>
        public int loadingDelay = 3;

        /// <summary>
        /// The player's score
        /// </summary>
        public int playerScore = 0;

        /// <summary>
        /// Reference for the bubble shooter.
        /// </summary>
        BubbleShooterController bubbleShooter;

        /// <summary>
        /// Reference to the Audio Controller.
        /// </summary>
        AudioController audioController;

        /// <summary>
        /// Canvas reference (GameObject)
        /// </summary>
        GameObject gameCanvas, playerCanvas;

        /// <summary>
        /// Canvas reference
        /// </summary>
        Canvas judgementCanvas;

        // Get objects references.
        private void Awake()
        {
            audioController = audioController = GameObject.Find("AudioManager").GetComponent<AudioController>();
            gameCanvas = GameObject.Find("GameCanvas");
            playerCanvas = GameObject.Find("PlayerCanvas");
            judgementCanvas = GameObject.Find("JudgementCanvas").GetComponent<Canvas>();
            bubbleShooter = GameObject.Find("BubbleShooter").GetComponent<BubbleShooterController>();
        }

        /// <summary>
        /// Set up level load manager when game starts
        /// </summary>
        void Start()
        {
            StartCoroutine(InitiateGame());
        }

        private void Update()
        {
            if (gameReady && !gameEnded)
            {
                // update UI idols
                UpdatePercentageIdols();

                // control game timer
                if (finishTimer <= 0)
                {
                    finishTimer = FINISH_TIMER_LIMIT;
                    StartCoroutine(Judgement());
                }
                else
                {
                    finishTimer -= Time.deltaTime;
                }
            }
        }

        /// <summary>
        /// Shoot game initial bubbles.
        /// </summary>
        IEnumerator InitiateGame()
        {
            foreach (string tag in Enum.GetNames(typeof(IdolTags)))
            {
                var limit = 1;
                if (tag == IdolTags.GodLove.ToString())
                    limit = 2;

                for (int i = 0; i < limit; i++)
                {
                    var bubble = bubbleShooter.GetBubble(tag);
                    bubble.eulerAngles = new Vector3(0, 0, UnityEngine.Random.Range(-BubbleShooterController.ANGULAR_LIMIT, BubbleShooterController.ANGULAR_LIMIT));
                    bubbleShooter.ShootBubble(bubble);
                    yield return new WaitForSecondsRealtime(1.0f);
                }
            }

            gameReady = true;
        }

        /// <summary>
        /// Play Judgement animation.
        /// Finish the game if GodLove idol is not the most representative (%)
        /// </summary>
        IEnumerator Judgement()
        {
            audioController.PlaySound(audioController.judgementClip, true);
            judgementCanvas.enabled = true;

            var sorted = idolPercentages.OrderByDescending(x => x.Value);
            if (sorted.First().Key != IdolTags.GodLove.ToString() && sorted.First().Value > idolPercentages[IdolTags.GodLove.ToString()])
            {
                judgementCanvas.enabled = false;
                gameEnded = true;
                var idol = Regex.Replace(sorted.First().Key, "([A-Z])", "$1");
                var message = GameObject.Find("EndCanvas").transform.Find("Message").GetComponent<Text>();
                message.text = $"Score: {playerScore}\n\nYou let {idol} be more important than God Love. Do never forget the first commandment!";
                GameObject.Find("EndCanvas").GetComponent<Canvas>().enabled = true;
            }
            else
            {
                yield return new WaitForSecondsRealtime(0.5f);
                judgementCanvas.enabled = false;
            }
        }

        /// <summary>
        /// Shoot game initial bubbles.
        /// </summary>
        void ResetGame()
        {
            Destroy(bubbleShooter);

            gameCanvas = null;
            playerCanvas = null;
            judgementCanvas = null;

            gameEnded = false;
            gameReady = false;
            playerScore = 0;
            finishTimer = FINISH_TIMER_LIMIT;
        }

        /// <summary>
        /// Update UI idols.
        /// </summary>
        void UpdatePercentageIdols()
        {
            foreach (string tag in Enum.GetNames(typeof(IdolTags)))
            {
                var totalBubbles = gameCanvas.transform.GetComponentsInChildren<Transform>()
                .Where(child => child.parent == gameCanvas.transform && Regex.Match(child.name, "^GameIdol").Success)
                .Where(bubble => bubble.gameObject.activeSelf == true);

                var percent = (float)totalBubbles.Where(bubble => bubble.tag == tag).Count() / totalBubbles.Count();
                playerCanvas.transform.Find($"PercentageIdols/{tag}/IdolF").GetComponent<Image>().fillAmount = percent;

                idolPercentages[tag] = percent;
            }
        }
    }
}