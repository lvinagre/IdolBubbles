using System;
using UnityEngine;

namespace com.lvinagre.idolBubbles
{
    public class AudioController : MonoBehaviour
    {
        /// <summary>
        /// Audio reference
        /// </summary>
        public AudioClip buttonClick, bubbleAttach, bubbleExplode, judgementClip;

        /// <summary>
        /// Play sounds.
        /// </summary>
        public void PlaySound(AudioClip audioClip, Boolean oneShot)
        {
            var audioSource = GetComponent<AudioSource>();
            if (oneShot)
            {
                audioSource.PlayOneShot(audioClip, 5.0f);
            }
            else
            {
                audioSource.clip = audioClip;
                audioSource.Play();
            }
        }
    }
}