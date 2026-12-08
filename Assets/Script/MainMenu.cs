using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Keyboard Menu")]
    [SerializeField] private Button[] menuButtons;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsMenuPanel;
    [SerializeField] private Color normalTextColor = Color.white;
    [SerializeField] private Color selectedTextColor = new Color(0.5f, 0.9f, 1f, 1f);
    [SerializeField] private float selectedScale = 1.12f;

    private int selectedIndex;
    private RectTransform[] buttonRects;
    private Vector3[] normalScales;
    private TextMeshProUGUI[] buttonLabels;

    void Awake()
    {
        CacheMenuReferences();
    }

    void Start()
    {
        SelectButton(0);
    }

    void Update()
    {
        if (!CanReadMainMenuInput()) return;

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

    public void StartGame()
    {
        if (SceneTransition.instance != null)
        {
            SceneTransition.instance.LoadScene("TutorialLevel");
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("TutorialLevel");
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    private void CacheMenuReferences()
    {
        if (menuButtons == null || menuButtons.Length == 0)
        {
            menuButtons = new[]
            {
                FindButton("Play"),
                FindButton("Options"),
                FindButton("Quit")
            };
        }

        if (mainMenuPanel == null)
            mainMenuPanel = FindGameObjectIncludeInactive("MainMenu");
        if (optionsMenuPanel == null)
            optionsMenuPanel = FindGameObjectIncludeInactive("OptionsMenu");

        buttonRects = new RectTransform[menuButtons.Length];
        normalScales = new Vector3[menuButtons.Length];
        buttonLabels = new TextMeshProUGUI[menuButtons.Length];

        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] == null) continue;

            buttonRects[i] = menuButtons[i].GetComponent<RectTransform>();
            normalScales[i] = buttonRects[i] != null ? buttonRects[i].localScale : Vector3.one;
            buttonLabels[i] = menuButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
        }
    }

    private bool CanReadMainMenuInput()
    {
        if (menuButtons == null || menuButtons.Length == 0)
            CacheMenuReferences();

        bool optionsOpen = optionsMenuPanel != null && optionsMenuPanel.activeInHierarchy;
        bool mainMenuOpen = mainMenuPanel == null || mainMenuPanel.activeInHierarchy;
        return mainMenuOpen && !optionsOpen;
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

    private Button FindButton(string objectName)
    {
        GameObject buttonObject = FindGameObjectIncludeInactive(objectName);
        return buttonObject != null ? buttonObject.GetComponent<Button>() : null;
    }

    private GameObject FindGameObjectIncludeInactive(string objectName)
    {
        GameObject[] objects = FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        foreach (GameObject obj in objects)
        {
            if (obj.name == objectName)
                return obj;
        }

        return null;
    }
}
