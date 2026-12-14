using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FoodBar : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private RectTransform icon;
    [SerializeField] private TMP_Text bonusText;
    [SerializeField] private Color normalColor = new Color(1f, 0.75f, 0.2f, 1f);
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float popScale = 1.7f;
    [SerializeField] private float popTime = 0.5f;

    private float last;
    private Coroutine popping;

    private void OnEnable()
    {
        GameEvents.FoodChanged += ShowFood;
    }

    private void OnDisable()
    {
        GameEvents.FoodChanged -= ShowFood;
    }

    private void Start()
    {
        bonusText.gameObject.SetActive(false);
    }

    private void ShowFood(float value)
    {
        fill.fillAmount = value;
        if (value < last)
        {
            if (popping != null)
            {
                StopCoroutine(popping);
            }
            popping = StartCoroutine(Pop());
        }
        last = value;
    }

    private IEnumerator Pop()
    {
        bonusText.gameObject.SetActive(true);
        float timer = 0f;
        while (timer < popTime)
        {
            float t = timer / popTime;
            icon.localScale = Vector3.one * Mathf.Lerp(popScale, 1f, t);
            fill.color = Color.Lerp(flashColor, normalColor, t);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        icon.localScale = Vector3.one;
        fill.color = normalColor;
        yield return new WaitForSecondsRealtime(0.6f);
        bonusText.gameObject.SetActive(false);
        popping = null;
    }
}
