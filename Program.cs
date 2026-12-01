using TextFile;

namespace Kingdom;

internal class Program
{
    static void Main(string[] args)
    {
        string inputFile = args.Length > 0 ? args[0] : "input.txt";

        TextFileReader reader = new TextFileReader(inputFile);

        List<Province> provinces = new List<Province>();
        string token;
        List<string> firstLineTokens = new List<string>();

        string line = reader.ReadLine();
        string[] parts = line.Trim().Split(' ');
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] != "") firstLineTokens.Add(parts[i]);
        }

        for (int i = 0; i < firstLineTokens.Count - 1; i += 2)
        {
            string pName = firstLineTokens[i];
            string pType = firstLineTokens[i + 1];
            ProvinceStatus status;
            if (pType == "K") status = RoyalStatus.Instance;
            else if (pType == "S") status = NeutralStatus.Instance;
            else status = EnemyStatus.Instance;
            provinces.Add(new Province(pName, status));
        }

        List<Knight> knights = new List<Knight>();
        string kName;
        while (reader.ReadString(out kName))
        {
            string kType;
            reader.ReadString(out kType);
            Knight k;
            if (kType == "v") k = new DaringKnight(kName, provinces);
            else if (kType == "b") k = new BraveKnight(kName, provinces);
            else k = new CarefulKnight(kName, provinces);
            knights.Add(k);
        }

        Console.WriteLine("--- KIRALYSAG SZIMULACIJA ---");
        Console.WriteLine();

        int round = 0;
        bool anyAlive = true;

        while (anyAlive)
        {
            round++;
            Console.WriteLine("--- " + round + ". kor ---");

            for (int i = 0; i < knights.Count; i++)
            {
                Knight knight = knights[i];
                if (knight.IsDead) continue;

                Console.WriteLine(knight.Name + " (" + KnightType(knight) + ", HP:" + knight.Hp + ") lep");

                if (knight.IsWounded())
                {
                    Console.WriteLine(knight.Name + " serultnek erzi magat");
                    knight.HealOrRetreat();
                }
                else
                {
                    bool stayAndFight = knight is BraveKnight && knight.CurrentProvince.Status.IsEnemy;

                    if (!stayAndFight)
                    {
                        bool moved = knight.MoveForward();
                        if (!moved)
                        {
                            Console.WriteLine(knight.Name + " elerte a kiralysag veget");
                            continue;
                        }
                    }

                    if (knight.IsDead) continue;

                    Province prov = knight.CurrentProvince;
                    Console.WriteLine(knight.Name + " tartomany: " + prov.Name + " (" + prov.Status.Label + "), HP: " + knight.Hp);

                    prov.Accept(knight);

                    if (!knight.IsDead)
                    {
                        Console.WriteLine(knight.Name + " HP a kor vegen: " + knight.Hp);
                    }
                }
            }

            anyAlive = false;
            for (int i = 0; i < knights.Count; i++)
            {
                if (!knights[i].IsDead && CanProgress(knights[i], provinces))
                {
                    anyAlive = true;
                    break;
                }
            }
        }

        Console.WriteLine();

        bool success = true;
        for (int i = 0; i < provinces.Count; i++)
        {
            if (provinces[i].Status.IsEnemy)
            {
                success = false;
                break;
            }
        }

        if (success)
        {
            Console.WriteLine("A kuldetes SIKERES!");
        }
        else
        {
            Console.Write("A kuldetes SIKERTELEN. Meg ellenseges tartomanyok: ");
            for (int i = 0; i < provinces.Count; i++)
            {
                if (provinces[i].Status.IsEnemy)
                {
                    Console.Write(provinces[i].Name + " ");
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine();

        bool hasFallen = false;
        for (int i = 0; i < knights.Count; i++)
        {
            if (knights[i].IsDead)
            {
                hasFallen = true;
                break;
            }
        }

        if (hasFallen)
        {
            Console.WriteLine("--- HOSI HALOTTAK ---");
            for (int i = 0; i < knights.Count; i++)
            {
                if (knights[i].IsDead)
                {
                    Console.WriteLine(knights[i].Name + " (" + KnightType(knights[i]) + ") - hosien esett el, dicsoeg nevének!");
                }
            }
        }
        else
        {
            Console.WriteLine("Minden lovag tuelelte a kuldetest.");
        }

        Console.WriteLine();
        Console.WriteLine("Tartomanyok vegso allapota:");
        for (int i = 0; i < provinces.Count; i++)
        {
            Console.WriteLine(provinces[i].Name + " " + provinces[i].Status.Label);
        }
    }

    static bool CanProgress(Knight k, List<Province> provinces)
    {
        for (int i = 0; i < provinces.Count; i++)
        {
            if (provinces[i] == k.CurrentProvince)
            {
                return i < provinces.Count - 1;
            }
        }
        return false;
    }

    static string KnightType(Knight k)
    {
        if (k is DaringKnight) return "vakmerő";
        if (k is BraveKnight) return "bator";
        return "ovatos";
    }
}
