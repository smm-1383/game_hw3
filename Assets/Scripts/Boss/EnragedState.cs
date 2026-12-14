using UnityEngine;

public class EnragedState : BossState
{
    private class Lane
    {
        public BossAttack[] attacks;
        public int index;
        public BossAttackState current;
    }

    private readonly Lane[] lanes;
    private float minionTimer;

    public EnragedState(Boss boss) : base(boss)
    {
        BossLane[] source = boss.Data.enragedLanes;
        lanes = new Lane[source.Length];
        for (int i = 0; i < lanes.Length; i++)
        {
            lanes[i] = new Lane();
            lanes[i].attacks = source[i].attacks;
        }
    }

    public override void Enter()
    {
        minionTimer = boss.Data.minionInterval / boss.Data.enragedRate * 0.5f;
        boss.ShowEnraged();
        foreach (Lane lane in lanes)
        {
            StartNext(lane);
        }
    }

    public override void Tick()
    {
        bool ownsPosition = false;
        foreach (Lane lane in lanes)
        {
            lane.current.Tick();
            if (lane.current.Done)
            {
                lane.current.Exit();
                StartNext(lane);
            }
            ownsPosition = ownsPosition || lane.current.OwnsPosition;
        }
        if (!ownsPosition)
        {
            boss.Patrol(boss.Data.enragedRate);
        }
        TickMinions();
    }

    public override void Exit()
    {
        foreach (Lane lane in lanes)
        {
            lane.current.Exit();
        }
    }

    private void StartNext(Lane lane)
    {
        BossAttack attack = lane.attacks[lane.index % lane.attacks.Length];
        lane.index++;
        lane.current = BossAttackFactory.Create(boss, attack, boss.Data.enragedRate);
        lane.current.Enter();
    }

    private void TickMinions()
    {
        minionTimer -= Time.deltaTime;
        if (minionTimer > 0f)
        {
            return;
        }
        minionTimer = boss.Data.minionInterval / boss.Data.enragedRate;
        for (int i = 0; i < boss.Data.minionCount; i++)
        {
            Vector3 position = boss.Muzzle() + new Vector3(Random.Range(-1.5f, 1.5f), 0f, 0f);
            boss.SpawnMinion(position);
        }
    }
}
