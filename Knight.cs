namespace Kingdom;

public abstract class Knight
{
    private static Random rng = new Random();

    public string Name { get; set; }
    public int Hp { get; set; }
    public bool IsDead { get; set; }

    protected int ProvinceIdx { get; set; }
    private List<Province> provinces;

    protected Knight(string name, List<Province> provinces)
    {
        Name = name;
        Hp = 100;
        IsDead = false;
        ProvinceIdx = 0;
        this.provinces = provinces;
    }

    public Province CurrentProvince
    {
        get { return provinces[ProvinceIdx]; }
    }

    public abstract bool IsWounded();

    public void TakeDamage(int amount)
    {
        Hp -= amount;
        if (Hp < 0) Hp = 0;
    }

    public void Die()
    {
        Hp = 0;
        IsDead = true;
        Console.WriteLine(Name + " hosi halalt halt a " + CurrentProvince.Name + " tartomanyban");
    }

    protected abstract int HealMax { get; }

    public void HealOrRetreat()
    {
        int royalIdx = -1;
        for (int i = ProvinceIdx; i >= 0; i--)
        {
            if (provinces[i].Status.IsRoyal)
            {
                royalIdx = i;
                break;
            }
        }
        if (royalIdx == -1) royalIdx = 0;

        if (royalIdx != ProvinceIdx)
        {
            Console.WriteLine(Name + " visszater: " + CurrentProvince.Name + " -> " + provinces[royalIdx].Name);
            ProvinceIdx = royalIdx;
        }
        else
        {
            Console.WriteLine(Name + " mar kiralyi tartomanyban van, gyogyul");
        }

        int heal = rng.Next(1, HealMax + 1);
        Hp = Math.Min(100, Hp + heal);
        Console.WriteLine(Name + " gyogyul +" + heal + " HP -> " + Hp + " HP");
    }

    public bool MoveForward()
    {
        if (ProvinceIdx + 1 >= provinces.Count) return false;
        ProvinceIdx++;
        return true;
    }

    public abstract void VisitProvince(Province province);
}

public class CarefulKnight : Knight
{
    public CarefulKnight(string name, List<Province> provinces) : base(name, provinces) { }

    public override bool IsWounded()
    {
        return Hp <= 90;
    }

    protected override int HealMax
    {
        get { return 20; }
    }

    public override void VisitProvince(Province province)
    {
        province.Visit(this);
    }
}

public class BraveKnight : Knight
{
    public BraveKnight(string name, List<Province> provinces) : base(name, provinces) { }

    public override bool IsWounded()
    {
        return Hp <= 40;
    }

    protected override int HealMax
    {
        get { return 30; }
    }

    public override void VisitProvince(Province province)
    {
        province.Visit(this);
    }
}

public class DaringKnight : Knight
{
    public DaringKnight(string name, List<Province> provinces) : base(name, provinces) { }

    public override bool IsWounded()
    {
        return false;
    }

    protected override int HealMax
    {
        get { return 40; }
    }

    public override void VisitProvince(Province province)
    {
        province.Visit(this);
    }
}
