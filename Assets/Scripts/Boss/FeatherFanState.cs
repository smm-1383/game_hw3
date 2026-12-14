using UnityEngine;

public class FeatherFanState : BossAttackState
{
    private float timer = 0.4f;

    public FeatherFanState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    protected override void Run()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = attack.interval / rate;
            Fan();
        }
        FinishAfterDuration();
    }

    private void Fan()
    {
        float center = boss.AimAngle();
        for (int i = 0; i < attack.count; i++)
        {
            float t = attack.count == 1 ? 0f : i / (attack.count - 1f) - 0.5f;
            boss.ShootFeather(boss.Muzzle(), center + t * attack.spread, attack.speed);
        }
    }
}
