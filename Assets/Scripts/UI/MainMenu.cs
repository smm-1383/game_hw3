using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueInfo;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button settingsBackButton;
    [SerializeField] private Selectable settingsFirst;

    private void Start()
    {
        SaveData save = SaveSystem.Load();
        continueButton.interactable = save != null;
        continueInfo.text = save != null ? "Level " + (save.levelIndex + 1) + " - Round " + (save.roundIndex + 1) : "";
        settingsPanel.SetActive(false);
        newGameButton.onClick.AddListener(NewGame);
        continueButton.onClick.AddListener(Continue);
        settingsButton.onClick.AddListener(OpenSettings);
        settingsBackButton.onClick.AddListener(CloseSettings);
        quitButton.onClick.AddListener(Quit);
        EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
    }

    private void NewGame()
    {
        GameManager.Instance.NewGame();
    }

    private void Continue()
    {
        GameManager.Instance.Continue();
    }

    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(settingsFirst.gameObject);
    }

    private void CloseSettings()
    {
        settingsPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(settingsButton.gameObject);
    }

    private void Quit()
    {
        Application.Quit();
    }
}
