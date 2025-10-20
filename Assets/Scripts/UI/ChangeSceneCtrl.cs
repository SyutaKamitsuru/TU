#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace UI
{
    public class ChangeSceneCtrl : MonoBehaviour
    {
#if UNITY_EDITOR
        [Header("切り替え先シーン（エディタ専用）")]
        public SceneAsset sceneAsset;
#endif
        [Header("切り替え先シーン名（ビルド用）")]
        public string sceneName;

        // UIボタンのOnClickで呼び出す用
        public void ChangeScene()
        {
            StartCoroutine(ChangeSceneWithDelay());
        }

        private IEnumerator ChangeSceneWithDelay()
        {
            yield return new WaitForSeconds(1.5f);

#if UNITY_EDITOR
            if (sceneAsset != null)
            {
                SceneManager.LoadScene(sceneAsset.name);
                yield break;
            }
#endif
            if (!string.IsNullOrEmpty(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.LogWarning("シーンがセットされていません。");
            }
        }
    }
} 