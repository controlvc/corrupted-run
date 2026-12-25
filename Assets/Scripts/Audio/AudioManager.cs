using System.Collections.Generic;
using UnityEngine;

namespace CorruptedRun
{
    /// <summary>Звукові ефекти та фонова музика.</summary>
    public class AudioManager : MonoBehaviour
    {
        private AudioSource sfx;
        private AudioSource music;
        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();

        public bool Muted { get; private set; }

        private void Awake()
        {
            sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.volume = 0.35f;
            music.clip = Resources.Load<AudioClip>("Audio/music");
            SetMuted(SaveSystem.LoadMuted());
            if (music.clip != null) music.Play();
        }

        public void PlaySfx(string clipName)
        {
            AudioClip clip;
            if (!clips.TryGetValue(clipName, out clip))
            {
                clip = Resources.Load<AudioClip>("Audio/" + clipName);
                clips[clipName] = clip;
            }
            if (clip != null) sfx.PlayOneShot(clip, 0.8f);
        }

        public void SetMuted(bool m)
        {
            Muted = m;
            sfx.mute = m;
            music.mute = m;
            SaveSystem.SaveMuted(m);
        }
    }
}
