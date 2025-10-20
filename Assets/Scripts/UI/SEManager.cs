using UnityEngine;
using System.Collections.Generic;

namespace UI
{
    public class SEManager : MonoBehaviour
    {
        [System.Serializable]
        public class SEEntry
        {
            public string seName;
            public AudioClip clip;
            [Range(0f, 1f)]
            public float volume = 1f; // 個別音量
        }

        [Header("管理するSEリスト")]
        public List<SEEntry> seList = new List<SEEntry>();

        [Header("再生用AudioSource")]
        public AudioSource audioSource;

        // 名前でSEを鳴らす（UIボタンのOnClickで使える）
        public void PlaySE(string seName)
        {
            var entry = seList.Find(e => e.seName == seName);
            if (entry != null && entry.clip != null && audioSource != null)
            {
                audioSource.PlayOneShot(entry.clip, entry.volume);
            }
            else
            {
                Debug.LogWarning($"SE '{seName}' が見つからない、またはAudioSource未設定");
            }
        }
    }
} 