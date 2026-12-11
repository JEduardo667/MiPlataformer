using UnityEngine;

namespace platform.Core
{
    [RequireComponent(typeof(AudioSource))]
    public class SFXPlayer : MonoBehaviour
    {
        [System.Serializable]
        struct ClipVolume
        {
            public AudioClip clip;
            [Range(0f, 1f)] public float volume;
        }

        [SerializeField, Range(0f, 1f)] float defaultVolume = 1f;
        [SerializeField] ClipVolume[] clipVolumes;
        [SerializeField] AudioClip[] randomClips;

        AudioSource audioSource;

        void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        // Unity events, uso de volumen propio si el clip esta en clipVolumes
        public void PlayClip(AudioClip clip)
        {
            if (clip == null) return;

            if (isActiveAndEnabled && audioSource != null)
            {
                audioSource.PlayOneShot(clip, GetVolumeForClip(clip));
            }
        }

        public void PlayClipPersistent(AudioClip clip)
        {
            if (clip == null) return;

            GameObject tempAudio = new GameObject($"SFX_{clip.name}");
            AudioSource tempSource = tempAudio.AddComponent<AudioSource>();
            tempSource.clip = clip;
            tempSource.volume = GetVolumeForClip(clip);
            tempSource.spatialBlend = 0f;
            tempSource.Play();
            Destroy(tempAudio, clip.length + 0.05f);
        }

        public void PlayRandom()
        {
            if (randomClips == null || randomClips.Length == 0) return;

            int randomIndex = Random.Range(0, randomClips.Length);
            PlayClip(randomClips[randomIndex]);
        }

        float GetVolumeForClip(AudioClip clip)
        {
            if (clipVolumes != null)
            {
                foreach (ClipVolume entry in clipVolumes)
                {
                    if (entry.clip == clip)
                    {
                        return entry.volume;
                    }
                }
            }

            return defaultVolume;
        }
    }
}
