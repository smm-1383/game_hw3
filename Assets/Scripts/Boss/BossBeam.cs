using UnityEngine;

public class BossBeam : MonoBehaviour, IPoolable, IHazard
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D hitArea;
    [SerializeField] private Color liveColor = new Color(2.5f, 0.4f, 0.4f, 1f);
    [SerializeField] private Color warningColor = new Color(1f, 0.3f, 0.3f, 0.35f);

    public void OnSpawn()
    {
        SetLive(false);
    }

    public void OnDespawn()
    {
    }

    public void SetLive(bool live)
    {
        hitArea.enabled = live;
        spriteRenderer.color = live ? liveColor : warningColor;
    }

    public void SetAngle(float angle)
    {
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void OnHitPlayer()
    {
    }
}
