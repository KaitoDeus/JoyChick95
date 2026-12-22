using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>WebGL Autoplay-compliant Audio manager enforcing first-click BGM unlock and mixer levels.</summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<string, AudioClip> _clips = new();
        private bool _unlocked;

        public float MasterVol { get; private set; } = 0.80f;
        public float BgmVol { get; private set; } = 0.65f;
        public float SfxVol { get; private set; } = 0.90f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            PreloadClips();
        }

        private void PreloadClips()
        {
            foreach (string name in new[] { "sfx_blip", "sfx_cash", "sfx_bell", "sfx_alarm", "sfx_party", "sfx_sizzle", "sfx_success", "bgm_store" })
            {
                var clip = Resources.Load<AudioClip>($"Audio/{name}");
                if (clip != null) _clips[name] = clip;
            }
        }

        public void ApplyVolumes(float master, float bgm, float sfx)
        {
            MasterVol = Mathf.Clamp01(master);
            BgmVol = Mathf.Clamp01(bgm);
            SfxVol = Mathf.Clamp01(sfx);
            if (_bgmSource != null) _bgmSource.volume = MasterVol * BgmVol * 0.6f;
        }

        /// <summary>Must be called from first user pointer interaction (START SHIFT / PLAY) per FR-UI-06.</summary>
        public void UnlockAndStartBgm()
        {
            if (_unlocked) return;
            _unlocked = true;
            if (_clips.TryGetValue("bgm_store", out var bgm) && _bgmSource != null)
            {
                _bgmSource.clip = bgm;
                _bgmSource.volume = MasterVol * BgmVol * 0.6f;
                _bgmSource.Play();
            }
        }

        public void PlaySfx(string clipName)
        {
            if (!_unlocked) _unlocked = true;
            if (_sfxSource == null || !_clips.TryGetValue(clipName, out var clip)) return;
            _sfxSource.PlayOneShot(clip, MasterVol * SfxVol);
        }
    }
}
