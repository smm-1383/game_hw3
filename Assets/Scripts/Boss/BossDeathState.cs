using UnityEngine;

public class BossDeathState : BossState
{
    private float timer;
    private float blast;
    private Vector3 origin;

    public BossDeathState(Boss boss) : base(boss)
    {
    }

    public override void Enter()
    {
        boss.Invulnerable = true;
        origin = boss.transform.position;
        timer = boss.Data.deathTime;
    }

    public override void Tick()
    {
        timer -= Time.deltaTime;
        blast -= Time.deltaTime;
        boss.transform.position = origin + (Vector3)(Random.insideUnitCircle * 0.15f);
        if (blast <= 0f)
        {
            blast = 0.15f;
            boss.Explode(Random.insideUnitCircle * 1.5f);
        }
        if (timer <= 0f)
        {
            boss.DropFood(boss.Data.deathFood);
            boss.Finish();
        }
    }
}
