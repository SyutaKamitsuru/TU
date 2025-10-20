using UnityEngine;
using System.Collections;

namespace UI
{
    public class QuitGameCtrl : MonoBehaviour
    {
        // UIボタンのOnClickで呼び出す用
        public void QuitGame()
        {
            StartCoroutine(QuitWithDelay());
        }

        private System.Collections.IEnumerator QuitWithDelay()
        {
            yield return new WaitForSeconds(1.5f);
#if UNITY_EDITOR
            // エディタ上では再生を停止
            UnityEditor.EditorApplication.isPlaying = false;
#else
            // ビルド後はアプリケーションを終了
            Application.Quit();
#endif
        }
    }
} 