using System;
using UnityEngine;

[Serializable]
public class BossAttack
{
    public BossAttackType type;
    public float duration = 4f;
    public float telegraph = 1f;
    public float interval = 1f;
    public int count = 5;
    public float spread = 30f;
    public float speed = 6f;
}

[Serializable]
public class BossLane
{
    public BossAttack[] attacks;
}

[CreateAssetMenu(fileName = "BossData", menuName = "ChickenShooter/Boss Data")]
public class BossDataSO : ScriptableObject
{
    public string bossName;
    public int maxHp = 300;
    [Range(0f, 1f)] public float enrageThreshold = 0.3f;
    public float hoverViewportY = 0.7f;
    public float moveSpeed = 3f;
    public float sideMargin = 2.5f;
    public float muzzleDrop = 1.5f;
    public float introSpeed = 5f;
    public float introPause = 1f;
    public Color warningColor = new Color(1f, 0.3f, 0.3f, 1f);
    public Color enragedTint = new Color(1f, 0.6f, 0.6f, 1f);
    public BossAttack[] attacks;
    public BossLane[] enragedLanes;
    public float enragedRate = 1.5f;
    public float minionInterval = 6f;
    public int minionCount = 3;
    public int minionHp = 1;
    public int maxMinions = 8;
    public EnemyDataSO minionData;
    public Chicken minionPrefab;
    public BossProjectile featherPrefab;
    public BossBeam beamPrefab;
    public float deathTime = 2.5f;
    public int deathFood = 8;
}
