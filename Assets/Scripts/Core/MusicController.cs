using UnityEngine;

namespace platform.Core
{
    [RequireComponent(typeof(AudioSource))]
    public class MusicController : MonoBehaviour
    {
        [SerializeField] AudioClip levelMusic;
        [SerializeField, Range(0f, 1f)] float normalVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] float pausedVolume = 0.2f;

        AudioSource audioSource;

        void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.spatialBlend = 0f;
            audioSource.volume = normalVolume;

            if (levelMusic != null)
            {
                audioSource.clip = levelMusic;
            }
        }

        void Start()
        {
            if (audioSource.clip != null && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }

        public void SetPauseVolume()
        {
            if (audioSource != null)
            {
                audioSource.volume = pausedVolume;
            }
        }

        public void SetNormalVolume()
        {
            if (audioSource != null)
            {
                audioSource.volume = normalVolume;
            }
        }
    }
}
