public static class BossAttackFactory
{
    public static BossAttackState Create(Boss boss, BossAttack attack, float rate)
    {
        switch (attack.type)
        {
            case BossAttackType.DiveSlam:
                return new DiveSlamState(boss, attack, rate);
            case BossAttackType.FeatherFan:
                return new FeatherFanState(boss, attack, rate);
            case BossAttackType.LaserSweep:
                return new LaserSweepState(boss, attack, rate);
            case BossAttackType.SpiralBarrage:
                return new SpiralBarrageState(boss, attack, rate);
            case BossAttackType.MinionWave:
                return new MinionWaveState(boss, attack, rate);
            default:
                return new EggRainState(boss, attack, rate);
        }
    }
}
