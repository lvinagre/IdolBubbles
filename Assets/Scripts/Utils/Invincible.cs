using UnityEngine;

namespace com.lvinagre.utils
{
    /// <summary>
    /// Invincible class.
    /// Makes GameObject invincible/indestructible.
    /// </summary>
    public class Invincible : MonoBehaviour
    {
        void Start()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
