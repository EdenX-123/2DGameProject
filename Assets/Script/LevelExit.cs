using UnityEngine;
using TMPro;

public class LevelExit : MonoBehaviour
{
    [SerializeField] private string MainMenu; // Inspector填下一关名字
    [Header("完成画面 UI")]
    public GameObject completePanel;
    public TextMeshProUGUI finalTimeText;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameTimer.instance != null)
                GameTimer.instance.StopTimer();

            // 显示完成画面
            if (completePanel != null)
                completePanel.SetActive(true);
            if (finalTimeText != null)
            {
                string finalTime = GameTimer.instance != null ? GameTimer.instance.GetFormattedTime() : "--:--:--";
                finalTimeText.text = "Final Time: " + finalTime;
            }

            // 暂停游戏
            Time.timeScale = 0f;
        }
    }
}
