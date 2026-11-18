using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text nameText;

    private void OnEnable()
    {
        panel.SetActive(false);
        GameEvents.BossSpawned += Show;
        GameEvents.BossHealthChanged += SetHealth;
        GameEvents.BossDied += Hide;
    }

    private void OnDisable()
    {
        GameEvents.BossSpawned -= Show;
        GameEvents.BossHealthChanged -= SetHealth;
        GameEvents.BossDied -= Hide;
    }

    private void Show(Boss boss)
    {
        nameText.text = boss.BossName;
        slider.value = 1f;
        panel.SetActive(true);
    }

    private void SetHealth(float percent)
    {
        slider.value = percent;
    }

    private void Hide()
    {
        panel.SetActive(false);
    }
}
