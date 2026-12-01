namespace Kingdom;

public class Province : IKnightVisitor
{
    public string Name { get; set; }
    public ProvinceStatus Status { get; set; }
    public int EnemyHp { get; set; }

    private static Random rng = new Random();

    public Province(string name, ProvinceStatus status)
    {
        Name = name;
        Status = status;
        if (status.IsEnemy)
        {
            EnemyHp = 100;
        }
        else
        {
            EnemyHp = 0;
        }
    }

    public void Accept(Knight knight)
    {
        knight.VisitProvince(this);
    }

    public void Visit(CarefulKnight knight)
    {
        HandleFight(knight, 20, 1);
    }

    public void Visit(BraveKnight knight)
    {
        if (Status.IsNeutral)
        {
            MakeRoyal(knight);
            return;
        }
        if (!Status.IsEnemy) return;

        int dmg = Battle(knight, 40);
        Console.WriteLine(Name + " 1. csata - sebzes: " + dmg + ", ellenseg HP: " + EnemyHp + ", " + knight.Name + " HP: " + knight.Hp);
        if (EnemyHp <= 0) { MakeNeutral(); return; }
        if (knight.Hp <= 0) { knight.Die(); return; }

        if (!knight.IsWounded())
        {
            dmg = Battle(knight, 40);
            Console.WriteLine(Name + " 2. csata - sebzes: " + dmg + ", ellenseg HP: " + EnemyHp + ", " + knight.Name + " HP: " + knight.Hp);
            if (EnemyHp <= 0) { MakeNeutral(); return; }
            if (knight.Hp <= 0) { knight.Die(); }
        }
    }

    public void Visit(DaringKnight knight)
    {
        if (Status.IsNeutral)
        {
            MakeRoyal(knight);
            return;
        }
        if (!Status.IsEnemy) return;

        int round = 0;
        while (knight.Hp > 0 && EnemyHp > 0)
        {
            round++;
            int dmg = Battle(knight, 40);
            Console.WriteLine(Name + " " + round + ". csata - sebzes: " + dmg + ", ellenseg HP: " + EnemyHp + ", " + knight.Name + " HP: " + knight.Hp);
        }

        if (knight.Hp <= 0 && !knight.IsDead)
        {
            knight.Die();
            return;
        }
        if (EnemyHp <= 0)
        {
            MakeNeutral();
        }
    }

    private void HandleFight(Knight knight, int maxDmg, int battles)
    {
        if (Status.IsRoyal) return;
        if (Status.IsNeutral) return;
        if (!Status.IsEnemy) return;

        for (int i = 0; i < battles; i++)
        {
            int dmg = Battle(knight, maxDmg);
            Console.WriteLine(Name + " " + (i + 1) + ". csata - sebzes: " + dmg + ", ellenseg HP: " + EnemyHp + ", " + knight.Name + " HP: " + knight.Hp);
            if (EnemyHp <= 0) { MakeNeutral(); return; }
            if (knight.Hp <= 0) { knight.Die(); return; }
        }
    }

    private int Battle(Knight knight, int maxDmg)
    {
        int dmg = rng.Next(1, maxDmg + 1);
        knight.TakeDamage(dmg);
        EnemyHp -= dmg;
        return dmg;
    }

    private void MakeRoyal(Knight knight)
    {
        Status = RoyalStatus.Instance;
        Console.WriteLine(Name + " kiralyi tartomany lett");
    }

    private void MakeNeutral()
    {
        Status = NeutralStatus.Instance;
        EnemyHp = 0;
        Console.WriteLine(Name + " az ellenseg megsemmisult, semleges lett");
    }

    public override string ToString()
    {
        return Name + " " + Status.Label;
    }
}
