using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button menuButton;

    private int score;

    private void OnEnable()
    {
        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.GameOver += Show;
    }

    private void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.GameOver -= Show;
    }

    private void Start()
    {
        panel.SetActive(false);
        retryButton.onClick.AddListener(Retry);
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
        EventSystem.current.SetSelectedGameObject(retryButton.gameObject);
    }

    private void Retry()
    {
        GameManager.Instance.Retry();
    }

    private void GoToMenu()
    {
        GameManager.Instance.GoToMenu();
    }
}
