using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VictoryScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button menuButton;

    private int score;

    private void OnEnable()
    {
        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.Victory += Show;
    }

    private void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.Victory -= Show;
    }

    private void Start()
    {
        panel.SetActive(false);
        menuButton.onClick.AddListener(GoToMenu);
    }

    private void OnScoreChanged(int value)
    {
        score = value;
    }

    private void Show()
    {
        scoreText.text = "Final score " + score;
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(menuButton.gameObject);
    }

    private void GoToMenu()
    {
        GameManager.Instance.GoToMenu();
    }
}
