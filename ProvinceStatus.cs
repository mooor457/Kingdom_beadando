namespace Kingdom;

public abstract class ProvinceStatus
{
    public abstract string Label { get; }
    public abstract bool IsRoyal { get; }
    public abstract bool IsNeutral { get; }
    public abstract bool IsEnemy { get; }
}

public sealed class RoyalStatus : ProvinceStatus
{
    public static readonly RoyalStatus Instance = new RoyalStatus();

    private RoyalStatus() { }

    public override string Label
    {
        get { return "K"; }
    }

    public override bool IsRoyal
    {
        get { return true; }
    }

    public override bool IsNeutral
    {
        get { return false; }
    }

    public override bool IsEnemy
    {
        get { return false; }
    }
}

public sealed class NeutralStatus : ProvinceStatus
{
    public static readonly NeutralStatus Instance = new NeutralStatus();

    private NeutralStatus() { }

    public override string Label
    {
        get { return "S"; }
    }

    public override bool IsRoyal
    {
        get { return false; }
    }

    public override bool IsNeutral
    {
        get { return true; }
    }

    public override bool IsEnemy
    {
        get { return false; }
    }
}

public sealed class EnemyStatus : ProvinceStatus
{
    public static readonly EnemyStatus Instance = new EnemyStatus();

    private EnemyStatus() { }

    public override string Label
    {
        get { return "E"; }
    }

    public override bool IsRoyal
    {
        get { return false; }
    }

    public override bool IsNeutral
    {
        get { return false; }
    }

    public override bool IsEnemy
    {
        get { return true; }
    }
}
