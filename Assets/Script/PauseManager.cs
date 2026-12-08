using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    [Header("Keyboard Menu")]
    [SerializeField] private Color normalTextColor = Color.white;
    [SerializeField] private Color selectedTextColor = new Color(0.5f, 0.9f, 1f, 1f);
    [SerializeField] private float selectedScale = 1.12f;

    private bool isPaused = false;
    private bool waitForGameplayInputRelease = false;
    private Button[] menuButtons;
    private RectTransform[] buttonRects;
    private Vector3[] normalScales;
    private TextMeshProUGUI[] buttonLabels;
    private int selectedIndex;

    public static bool IsPaused { get; private set; }
    public static bool IsGameplayInputBlocked => IsPaused || ActiveInstance?.waitForGameplayInputRelease == true;
    private static PauseManager ActiveInstance;

    void Awake()
    {
        Time.timeScale = 1f; // 确保游戏开始时是正常速度
        isPaused = false;
        IsPaused = false;
        waitForGameplayInputRelease = false;
        ActiveInstance = this;
        CachePauseMenuButtons();
    }
    
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }

        if (isPaused)
            ReadPauseMenuInput();

        if (!isPaused && waitForGameplayInputRelease && !IsAnyGameplayKeyPressed())
            waitForGameplayInputRelease = false;
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // pause
        isPaused = true;
        IsPaused = true;
        waitForGameplayInputRelease = true;
        GameTimer.instance?.PauseTimer();
        CachePauseMenuButtons();
        SelectButton(0);
    }

    public void Resume()
    {
        ClearSelectionVisuals();
        pausePanel.SetActive(false);
        Time.timeScale = 1f; // continue
        isPaused = false;
        IsPaused = false;
        waitForGameplayInputRelease = true;
        GameTimer.instance?.ResumeTimer();
    }

    public void QuitGame()
    {
        Time.timeScale = 1f; // continue
        isPaused = false;
        IsPaused = false;
        if (SceneTransition.instance != null)
        {
            SceneTransition.instance.LoadScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    private bool IsAnyGameplayKeyPressed()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return false;

        return keyboard.leftArrowKey.isPressed ||
               keyboard.rightArrowKey.isPressed ||
               keyboard.zKey.isPressed ||
               keyboard.spaceKey.isPressed ||
               keyboard.xKey.isPressed ||
               keyboard.cKey.isPressed;
    }

    private void ReadPauseMenuInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
        {
            MoveSelection(-1);
        }
        else if (keyboard.downArrowKey.wasPressedThisFrame)
        {
            MoveSelection(1);
        }

        if (keyboard.zKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame ||
            keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            ConfirmSelection();
        }
    }

    private void CachePauseMenuButtons()
    {
        if (pausePanel == null) return;

        Button[] allButtons = pausePanel.GetComponentsInChildren<Button>(true);
        menuButtons = System.Array.FindAll(allButtons, button =>
            button != null && button.interactable && button.onClick.GetPersistentEventCount() > 0);

        System.Array.Sort(menuButtons, (a, b) => GetButtonY(b).CompareTo(GetButtonY(a)));

        buttonRects = new RectTransform[menuButtons.Length];
        normalScales = new Vector3[menuButtons.Length];
        buttonLabels = new TextMeshProUGUI[menuButtons.Length];

        for (int i = 0; i < menuButtons.Length; i++)
        {
            buttonRects[i] = menuButtons[i].GetComponent<RectTransform>();
            normalScales[i] = buttonRects[i] != null ? buttonRects[i].localScale : Vector3.one;
            buttonLabels[i] = menuButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
        }
    }

    private void MoveSelection(int direction)
    {
        if (menuButtons == null || menuButtons.Length == 0) return;

        int nextIndex = selectedIndex;
        for (int i = 0; i < menuButtons.Length; i++)
        {
            nextIndex = (nextIndex + direction + menuButtons.Length) % menuButtons.Length;
            if (menuButtons[nextIndex] != null && menuButtons[nextIndex].interactable)
            {
                SelectButton(nextIndex);
                return;
            }
        }
    }

    private void SelectButton(int index)
    {
        if (menuButtons == null || menuButtons.Length == 0) return;

        selectedIndex = Mathf.Clamp(index, 0, menuButtons.Length - 1);

        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (buttonRects != null && i < buttonRects.Length && buttonRects[i] != null)
                buttonRects[i].localScale = normalScales[i] * (i == selectedIndex ? selectedScale : 1f);

            if (buttonLabels != null && i < buttonLabels.Length && buttonLabels[i] != null)
                buttonLabels[i].color = i == selectedIndex ? selectedTextColor : normalTextColor;
        }
    }

    private void ConfirmSelection()
    {
        if (menuButtons == null || selectedIndex < 0 || selectedIndex >= menuButtons.Length) return;
        if (menuButtons[selectedIndex] == null || !menuButtons[selectedIndex].interactable) return;

        menuButtons[selectedIndex].onClick.Invoke();
    }

    private void ClearSelectionVisuals()
    {
        if (menuButtons == null) return;

        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (buttonRects != null && i < buttonRects.Length && buttonRects[i] != null)
                buttonRects[i].localScale = normalScales[i];

            if (buttonLabels != null && i < buttonLabels.Length && buttonLabels[i] != null)
                buttonLabels[i].color = normalTextColor;
        }
    }

    private float GetButtonY(Button button)
    {
        RectTransform rect = button != null ? button.GetComponent<RectTransform>() : null;
        return rect != null ? rect.anchoredPosition.y : 0f;
    }
}
