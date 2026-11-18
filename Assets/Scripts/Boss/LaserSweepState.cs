using UnityEngine;

public class LaserSweepState : BossAttackState
{
    private BossBeam beam;
    private float startAngle;
    private float sweepTime;
    private int sweeps;
    private bool live;

    public LaserSweepState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    public override bool OwnsPosition
    {
        get { return true; }
    }

    public override void Enter()
    {
        beam = PoolManager.Instance.Get(boss.Data.beamPrefab, boss.Muzzle(), Quaternion.identity);
        startAngle = boss.PlayerX() >= boss.transform.position.x ? -attack.spread : attack.spread;
        beam.SetAngle(startAngle);
    }

    public override void Exit()
    {
        PoolManager.Instance.Release(beam.gameObject);
    }

    protected override void Run()
    {
        beam.transform.position = boss.Muzzle();
        if (!live)
        {
            if (elapsed >= attack.telegraph / rate)
            {
                live = true;
                beam.SetLive(true);
                GameEvents.Sfx?.Invoke(SfxType.LaserSweep);
            }
            return;
        }
        sweepTime += Time.deltaTime;
        float t = Mathf.Clamp01(sweepTime * rate / attack.duration);
        float from = sweeps % 2 == 0 ? startAngle : -startAngle;
        beam.SetAngle(Mathf.Lerp(from, -from, t));
        if (t >= 1f)
        {
            sweeps++;
            sweepTime = 0f;
            if (sweeps >= attack.count)
            {
                Done = true;
            }
        }
    }
}
