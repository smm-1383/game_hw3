using UnityEngine;

public class BossProjectile : MonoBehaviour, IBombable, IPoolable, IHazard
{
    [SerializeField] private float spriteAngle = 45f;

    private Vector2 direction;
    private float speed;

    public void OnSpawn()
    {
        BombRegistry.Add(this);
    }

    public void OnDespawn()
    {
        BombRegistry.Remove(this);
    }

    public void Launch(Vector2 launchDirection, float launchSpeed)
    {
        direction = launchDirection.normalized;
        speed = launchSpeed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - spriteAngle;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        Vector3 position = transform.position;
        bool outside = position.y < ScreenArea.Bottom - 1f || position.y > ScreenArea.Top + 2f || position.x < ScreenArea.Left - 1f || position.x > ScreenArea.Right + 1f;
        if (outside)
        {
            PoolManager.Instance.Release(gameObject);
        }
    }

    public void OnBomb(float bossPercent)
    {
        PoolManager.Instance.Release(gameObject);
    }

    public void OnHitPlayer()
    {
        PoolManager.Instance.Release(gameObject);
    }
}
