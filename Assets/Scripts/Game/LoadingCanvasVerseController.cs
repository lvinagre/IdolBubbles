using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace com.lvinagre.idolBubbles
{
    /// <summary>
    /// Loading Canvas Verse Controller class.
    /// Show random verses on loading screens.
    /// </summary>
    public class LoadingCanvasVerseController : MonoBehaviour
    {
        private void OnEnable()
        {
            var randomVerse = Verses.list.ElementAt(Random.Range(0, Verses.list.Count() - 1));
            transform.Find("Panel/VerseReference").GetComponent<Text>().text = randomVerse.Key;
            transform.Find("Panel/Verse").GetComponent<Text>().text = randomVerse.Value;
        }
    }
}