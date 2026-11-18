using System.Collections.Generic;
using UnityEngine;

public class Boss : Enemy
{
    [SerializeField] private BossDataSO bossData;

    private readonly BossStateMachine machine = new BossStateMachine();
    private readonly List<Chicken> minions = new List<Chicken>();
    private Collider2D body;
    private int currentMaxHp;
    private int attackIndex;
    private int direction = 1;
    private bool enraged;
    private bool dying;

    public BossDataSO Data
    {
        get { return bossData; }
    }

    public string BossName
    {
        get { return bossData.bossName; }
    }

    public bool Invulnerable { get; set; }

    public float HealthPercent
    {
        get { return Mathf.Clamp01((float)hp / currentMaxHp); }
    }

    public bool IsEnraged
    {
        get { return enraged; }
    }

    protected override void Awake()
    {
        base.Awake();
        body = GetComponent<Collider2D>();
    }

    public override void OnSpawn()
    {
        base.OnSpawn();
        body.enabled = true;
        enraged = false;
        dying = false;
        Invulnerable = true;
        attackIndex = 0;
        minions.Clear();
        direction = Random.value < 0.5f ? -1 : 1;
        transform.rotation = Quaternion.identity;
    }

    public void Begin(float hpMul)
    {
        currentMaxHp = Mathf.Max(1, Mathf.RoundToInt(bossData.maxHp * hpMul));
        Setup(data, currentMaxHp);
        machine.Clear();
        transform.position = new Vector3(0f, ScreenArea.Top + 3f, 0f);
        machine.ChangeState(new BossIntroState(this));
        GameEvents.BossSpawned?.Invoke(this);
        GameEvents.BossHealthChanged?.Invoke(1f);
    }

    protected override void Update()
    {
        base.Update();
        machine.Tick();
        if (enraged && !dying)
        {
            spriteRenderer.color = Color.Lerp(bossData.enragedTint, bossData.warningColor, Mathf.PingPong(Time.time * 3f, 1f));
        }
        BossAttackState attack = machine.Current as BossAttackState;
        if (attack == null)
        {
            return;
        }
        if (!attack.OwnsPosition)
        {
            Patrol(1f);
        }
        if (attack.Done)
        {
            NextAttack();
        }
    }

    public void NextAttack()
    {
        BossAttack attack = bossData.attacks[attackIndex % bossData.attacks.Length];
        attackIndex++;
        machine.ChangeState(BossAttackFactory.Create(this, attack, 1f));
    }

    public override void TakeDamage(int amount)
    {
        if (Invulnerable || dying)
        {
            return;
        }
        base.TakeDamage(amount);
        GameEvents.BossHealthChanged?.Invoke(HealthPercent);
        if (!dying && !enraged && HealthPercent < bossData.enrageThreshold)
        {
            enraged = true;
            GameEvents.BossEnraged?.Invoke();
            machine.ChangeState(new EnragedState(this));
        }
    }

    public override void OnBomb(float bossPercent)
    {
        TakeDamage(Mathf.CeilToInt(currentMaxHp * bossPercent));
    }

    public override void OnHitPlayer()
    {
    }

    protected override void Die()
    {
        if (dying)
        {
            return;
        }
        dying = true;
        Invulnerable = true;
        body.enabled = false;
        machine.ChangeState(new BossDeathState(this));
    }

    public void Finish()
    {
        for (int i = minions.Count - 1; i >= 0; i--)
        {
            minions[i].OnBomb(0f);
        }
        GameEvents.BossDied?.Invoke();
        base.Die();
    }

    public Vector3 HoverPosition(float x)
    {
        return new Vector3(x, ScreenArea.FromViewport(0.5f, bossData.hoverViewportY).y, 0f);
    }

    public bool MoveToward(Vector3 target, float speed)
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        return transform.position == target;
    }

    public void Patrol(float rate)
    {
        Vector3 position = transform.position;
        float step = bossData.moveSpeed * rate * Time.deltaTime;
        position.y = Mathf.MoveTowards(position.y, HoverPosition(0f).y, step);
        position.x += direction * step;
        if (position.x > ScreenArea.Right - bossData.sideMargin)
        {
            direction = -1;
        }
        else if (position.x < ScreenArea.Left + bossData.sideMargin)
        {
            direction = 1;
        }
        transform.position = position;
    }

    public Vector3 Muzzle()
    {
        return transform.position + Vector3.down * bossData.muzzleDrop;
    }

    public float PlayerX()
    {
        if (PlayerController.Instance == null)
        {
            return transform.position.x;
        }
        return PlayerController.Instance.transform.position.x;
    }

    public float AimAngle()
    {
        Vector3 target = Muzzle() + Vector3.down;
        if (PlayerController.Instance != null)
        {
            target = PlayerController.Instance.transform.position;
        }
        Vector3 aim = target - Muzzle();
        aim.y = Mathf.Min(aim.y, -Mathf.Abs(aim.x) * 0.5f - 1f);
        return Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
    }

    public void ShootEgg(Vector3 position, float angle, float speed)
    {
        Egg egg = PoolManager.Instance.Get(data.eggPrefab, position, Quaternion.identity);
        egg.Launch(Direction(angle), speed);
    }

    public void ShootFeather(Vector3 position, float angle, float speed)
    {
        BossProjectile feather = PoolManager.Instance.Get(bossData.featherPrefab, position, Quaternion.identity);
        feather.Launch(Direction(angle), speed);
    }

    public void SpawnMinion(Vector3 position)
    {
        if (minions.Count >= bossData.maxMinions)
        {
            return;
        }
        Chicken minion = PoolManager.Instance.Get(bossData.minionPrefab, position, Quaternion.identity);
        minion.InitMinion(bossData.minionData, bossData.minionHp);
        minion.Removed += OnMinionRemoved;
        minions.Add(minion);
    }

    private void OnMinionRemoved(Enemy minion)
    {
        minions.Remove((Chicken)minion);
    }

    public void Warn(float time)
    {
        spriteRenderer.color = Color.Lerp(data.tint, bossData.warningColor, Mathf.PingPong(time * 6f, 1f));
    }

    public void ShowEnraged()
    {
        spriteRenderer.color = bossData.enragedTint;
    }

    public void ResetTint()
    {
        spriteRenderer.color = enraged ? bossData.enragedTint : data.tint;
    }

    public void Explode(Vector2 offset)
    {
        if (data.deathEffect != null)
        {
            PoolManager.Instance.Get(data.deathEffect, transform.position + (Vector3)offset, Quaternion.identity);
        }
    }

    public void DropFood(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 position = transform.position + new Vector3(Random.Range(-2f, 2f), Random.Range(-1f, 1f), 0f);
            PoolManager.Instance.Get(data.foodPrefab, position, Quaternion.identity);
        }
    }

    private Vector2 Direction(float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }
}
