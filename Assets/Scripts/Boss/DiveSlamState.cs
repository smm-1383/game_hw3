using UnityEngine;

public class DiveSlamState : BossAttackState
{
    private enum Phase
    {
        Telegraph,
        Ram,
        Return
    }

    private Phase phase;
    private Vector3 target;
    private float phaseTime;
    private int dives;

    public DiveSlamState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    public override bool OwnsPosition
    {
        get { return true; }
    }

    public override void Enter()
    {
        phase = Phase.Telegraph;
    }

    public override void Exit()
    {
        boss.ResetTint();
    }

    protected override void Run()
    {
        phaseTime += Time.deltaTime;
        switch (phase)
        {
            case Phase.Telegraph:
                Telegraph();
                break;
            case Phase.Ram:
                Ram();
                break;
            case Phase.Return:
                Return();
                break;
        }
    }

    private void Telegraph()
    {
        boss.Warn(phaseTime);
        if (phaseTime < attack.telegraph * 0.6f)
        {
            Vector3 hover = boss.HoverPosition(boss.PlayerX());
            boss.MoveToward(hover, boss.Data.moveSpeed * 1.5f);
        }
        if (phaseTime >= attack.telegraph)
        {
            target = new Vector3(boss.transform.position.x, ScreenArea.Bottom - 2f, 0f);
            boss.ResetTint();
            Change(Phase.Ram);
        }
    }

    private void Ram()
    {
        if (boss.MoveToward(target, attack.speed * (1f + (rate - 1f) * 0.4f)))
        {
            Change(Phase.Return);
        }
    }

    private void Return()
    {
        if (boss.MoveToward(boss.HoverPosition(boss.transform.position.x), attack.speed * 0.4f))
        {
            dives++;
            if (dives >= attack.count)
            {
                Done = true;
                return;
            }
            Change(Phase.Telegraph);
        }
    }

    private void Change(Phase next)
    {
        phase = next;
        phaseTime = 0f;
    }
}
