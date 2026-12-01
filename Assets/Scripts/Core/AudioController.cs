using System.Collections.Generic;
using UnityEngine;

namespace QuarantineTp.Core
{
    public class AudioController : MonoBehaviour
    {
        private static AudioController _instance;
        public static AudioController Instance => _instance != null ? _instance : (_instance = FindObjectOfType<AudioController>());

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, float> _lastPlayed = new Dictionary<string, float>();

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = 0.34f;
            _bgmSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
        }

        void Start()
        {
            AudioClip bgm = GetClip("bgm_horror_drone");
            if (bgm != null)
            {
                _bgmSource.clip = bgm;
                _bgmSource.Play();
            }
        }

        public void PlaySfx(string clipName, float volume = 0.65f, float minInterval = 0.06f)
        {
            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(clipName, out float last) && now - last < minInterval) return;
            _lastPlayed[clipName] = now;

            AudioClip clip = GetClip(clipName);
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, volume);
            }
        }

        private AudioClip GetClip(string name)
        {
            if (_clips.TryGetValue(name, out AudioClip cached)) return cached;
            AudioClip c = Resources.Load<AudioClip>("Audio/" + name);
            _clips[name] = c;
            return c;
        }
    }
}
