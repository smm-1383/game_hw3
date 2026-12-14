using UnityEngine;

public class EggRainState : BossAttackState
{
    private float timer = 0.4f;

    public EggRainState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    protected override void Run()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = attack.interval / rate;
            Volley();
        }
        FinishAfterDuration();
    }

    private void Volley()
    {
        float center = boss.AimAngle();
        for (int i = 0; i < attack.count; i++)
        {
            float t = attack.count == 1 ? 0f : i / (attack.count - 1f) - 0.5f;
            float angle = center + t * attack.spread + Random.Range(-2f, 2f);
            boss.ShootEgg(boss.Muzzle() + new Vector3(Random.Range(-0.4f, 0.4f), 0f, 0f), angle, attack.speed);
        }
    }
}
