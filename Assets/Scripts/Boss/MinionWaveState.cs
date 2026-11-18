using UnityEngine;

public class MinionWaveState : BossAttackState
{
    private float timer = 0.3f;
    private int spawned;

    public MinionWaveState(Boss boss, BossAttack attack, float rate) : base(boss, attack, rate)
    {
    }

    protected override void Run()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f && spawned < attack.count)
        {
            timer = attack.interval / rate;
            spawned++;
            float x = Random.Range(ScreenArea.Left + 1f, ScreenArea.Right - 1f);
            boss.SpawnMinion(new Vector3(x, ScreenArea.Top + 1f, 0f));
        }
        FinishAfterDuration();
    }
}
