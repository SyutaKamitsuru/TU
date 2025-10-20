using UnityEngine;

public class PauseWindowController : MonoBehaviour
{
    public GameObject pauseWindow; // ポーズウィンドウのPanel

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePauseWindow();
        }
    }

    void TogglePauseWindow()
    {
        isPaused = !isPaused;
        pauseWindow.SetActive(isPaused);

        // 必要ならゲーム停止処理
        //Time.timeScale = isPaused ? 0f : 1f;
    }
}
