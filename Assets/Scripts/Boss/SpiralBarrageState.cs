using UnityEngine;

public class SpiralBarrageState : BossAttackState
{
    private float timer = 0.3f;
    private float turn;

    public SpiralBarrageState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    protected override void Run()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = attack.interval / rate;
            Shoot();
        }
        FinishAfterDuration();
    }

    private void Shoot()
    {
        turn += attack.spread;
        for (int i = 0; i < attack.count; i++)
        {
            float angle = turn + i * 360f / attack.count;
            boss.ShootFeather(boss.Muzzle(), angle, attack.speed);
        }
    }
}
