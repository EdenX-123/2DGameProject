using UnityEngine;

public class StartLevelExit : MonoBehaviour
{
    [SerializeField] private string MainGame; // Inspector填下一关名字

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameTimer.instance != null)
                GameTimer.instance.StartTimer();

            if (SceneTransition.instance != null)
            {
                SceneTransition.instance.LoadScene(MainGame);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(MainGame);
            }
        }
    }
}
