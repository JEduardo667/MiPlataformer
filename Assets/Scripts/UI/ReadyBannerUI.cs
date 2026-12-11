using System.Collections;
using TMPro;
using UnityEngine;

namespace platform.UI
{
    public class ReadyBannerUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI readyText;
        [SerializeField] string message = "READY";
        [SerializeField] float letterDelay = 0.1f;
        [SerializeField] float holdAfterTyping = 0.2f;
        [SerializeField] int blinkCount = 2;
        [SerializeField] float blinkInterval = 0.18f;

        void Awake()
        {
            if (readyText != null)
            {
                readyText.text = string.Empty;
                readyText.enabled = false;
            }
        }

        public IEnumerator PlayReadyRoutine()
        {
            if (readyText == null) yield break;

            readyText.text = string.Empty;
            readyText.enabled = true;

            // aparicion letra por letra 
            for (int i = 1; i <= message.Length; i++)
            {
                readyText.text = message.Substring(0, i);
                yield return new WaitForSeconds(letterDelay);
            }

            yield return new WaitForSeconds(holdAfterTyping);

            for (int i = 0; i < blinkCount; i++)
            {
                readyText.enabled = false;
                yield return new WaitForSeconds(blinkInterval);

                readyText.enabled = true;
                yield return new WaitForSeconds(blinkInterval);
            }

            readyText.enabled = false;
            readyText.text = string.Empty;
        }
    }
}
