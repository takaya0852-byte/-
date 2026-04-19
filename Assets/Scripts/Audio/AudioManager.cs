using System.Collections.Generic;
using UnityEngine;
using ReverseRun.Core;

namespace ReverseRun.Audio
{
    /// <summary>
    /// 効果音と軽い振動を担当するシンプルなマネージャ。
    /// GameEvents.OnPlaySfx(id) を購読して発音するだけの疎結合設計。
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [System.Serializable]
        public class Sfx
        {
            public string id;
            public AudioClip clip;
            [Range(0, 1)] public float volume = 1f;
        }

        [SerializeField] private AudioSource source;
        [SerializeField] private Sfx[] sfxList;

        private Dictionary<string, Sfx> _map;

        private void Awake()
        {
            _map = new Dictionary<string, Sfx>();
            foreach (var s in sfxList)
            {
                if (s != null && !string.IsNullOrEmpty(s.id)) _map[s.id] = s;
            }
        }

        private void OnEnable()  => GameEvents.OnPlaySfx += Play;
        private void OnDisable() => GameEvents.OnPlaySfx -= Play;

        public void Play(string id)
        {
            if (string.IsNullOrEmpty(id) || source == null) return;
            if (_map.TryGetValue(id, out var s) && s.clip != null)
            {
                source.PlayOneShot(s.clip, s.volume);
            }

            // 軽い振動 (モバイル)
#if UNITY_ANDROID || UNITY_IOS
            if (id == "Explode")      Handheld.Vibrate();
            else if (id == "Click")   Handheld.Vibrate();
#endif
        }
    }
}
