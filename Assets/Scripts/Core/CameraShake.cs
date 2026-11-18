using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float hitDuration = 0.2f;
    [SerializeField] private float hitMagnitude = 0.12f;
    [SerializeField] private float enrageDuration = 0.6f;
    [SerializeField] private float enrageMagnitude = 0.3f;
    [SerializeField] private float bossDeathDuration = 1f;
    [SerializeField] private float bossDeathMagnitude = 0.5f;

    private Vector3 origin;
    private Coroutine running;

    private void Awake()
    {
        origin = transform.localPosition;
    }

    private void OnEnable()
    {
        GameEvents.PlayerDamaged += OnPlayerDamaged;
        GameEvents.BossEnraged += OnBossEnraged;
        GameEvents.BossDied += OnBossDied;
    }

    private void OnDisable()
    {
        GameEvents.PlayerDamaged -= OnPlayerDamaged;
        GameEvents.BossEnraged -= OnBossEnraged;
        GameEvents.BossDied -= OnBossDied;
    }

    private void OnPlayerDamaged()
    {
        Shake(hitDuration, hitMagnitude);
    }

    private void OnBossEnraged()
    {
        Shake(enrageDuration, enrageMagnitude);
    }

    private void OnBossDied()
    {
        Shake(bossDeathDuration, bossDeathMagnitude);
    }

    public void Shake(float duration, float magnitude)
    {
        if (running != null)
        {
            StopCoroutine(running);
        }
        running = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float timer = 0f;
        while (timer < duration)
        {
            float fade = 1f - timer / duration;
            Vector2 offset = Random.insideUnitCircle * magnitude * fade;
            transform.localPosition = origin + new Vector3(offset.x, offset.y, 0f);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localPosition = origin;
        running = null;
    }
}
