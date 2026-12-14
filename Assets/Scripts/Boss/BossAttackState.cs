using UnityEngine;

public abstract class BossAttackState : BossState
{
    protected readonly BossAttack attack;
    protected readonly float rate;
    protected float elapsed;

    public bool Done { get; protected set; }

    public virtual bool OwnsPosition
    {
        get { return false; }
    }

    protected BossAttackState(Boss boss, BossAttack attack, float rate) : base(boss)
    {
        this.attack = attack;
        this.rate = rate;
    }

    public override void Tick()
    {
        elapsed += Time.deltaTime;
        Run();
    }

    protected abstract void Run();

    protected void FinishAfterDuration()
    {
        if (elapsed >= attack.duration)
        {
            Done = true;
        }
    }
}
