using UnityEngine;

public class BossIntroState : BossState
{
    private float pause;

    public BossIntroState(Boss boss) : base(boss)
    {
    }

    public override void Enter()
    {
        boss.Invulnerable = true;
        pause = boss.Data.introPause;
    }

    public override void Tick()
    {
        if (!boss.MoveToward(boss.HoverPosition(boss.transform.position.x), boss.Data.introSpeed))
        {
            return;
        }
        pause -= Time.deltaTime;
        if (pause <= 0f)
        {
            boss.NextAttack();
        }
    }

    public override void Exit()
    {
        boss.Invulnerable = false;
    }
}
