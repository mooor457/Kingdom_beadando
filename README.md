# Kingdom Simulation

A console application in C# (.NET 9) that simulates knights marching through a chain of provinces, fighting enemies and reclaiming land for the kingdom. Written as a university assignment to practice object-oriented design.

## How it works

The kingdom is a line of provinces. Each province is in one of three states:

| Code | State   | Meaning                                    |
|------|---------|--------------------------------------------|
| `K`  | Royal   | Safe territory, knights can heal here      |
| `S`  | Neutral | Empty land, can be claimed for the crown   |
| `E`  | Enemy   | Held by an enemy with 100 HP, must be beaten |

Every knight starts in the first province with 100 HP. The simulation runs in rounds. In each round every living knight either:

- **retreats and heals**, if wounded: goes back to the nearest royal province behind them and recovers some HP, or
- **moves forward** one province and acts on it: fights an enemy, or claims a neutral province for the crown.

The simulation ends when no living knight can progress any further. The mission succeeds if no enemy provinces remain. The program then prints the fallen knights and the final state of every province.

### Knight types

| Code | Type    | Wounded at | Max heal | Behavior |
|------|---------|------------|----------|----------|
| `o`  | Careful | HP ≤ 90    | 20       | One short fight per visit (max 20 damage per blow); does not claim neutral land |
| `b`  | Brave   | HP ≤ 40    | 30       | Up to two fights per round (max 40 damage); stays to keep fighting in an enemy province; claims neutral land |
| `v`  | Daring  | never      | 40       | Fights to the death; claims neutral land |

Damage in a fight is random (1 to the knight's maximum) and is dealt to both the knight and the enemy, so results differ from run to run.

## Input format

The program reads a text file (default: `input.txt`). The first line lists the provinces as `name type` pairs. Every following entry is a knight as `name type`. Whitespace-separated.

```
egy K kettő E három K négy E öt S
Falánk v
Sudár b
Köpcös o
Nyúlánk b
```

This describes five provinces (`egy` royal, `kettő` enemy, `három` royal, `négy` enemy, `öt` neutral) and four knights.

## Build and run

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/YOUR-USERNAME/Kingdom_beadando.git
cd Kingdom_beadando
dotnet run
```

To use a different input file:

```bash
dotnet run -- path/to/other_input.txt
```

## Project structure

```
Kingdom_beadando/
├── Program.cs          # input parsing, simulation loop, result output
├── Knight.cs           # abstract Knight + CarefulKnight, BraveKnight, DaringKnight
├── Province.cs         # province logic: fights, claiming land
├── ProvinceStatus.cs   # Royal / Neutral / Enemy status objects
├── IKnightVisitor.cs   # visitor interface
├── TextFileReader.cs   # text file reading helper
├── input.txt           # sample input
├── Kingdom_beadando.csproj
└── Kingdom_beadando.sln
```

## Design notes

- **Visitor pattern.** A province accepts a knight and the knight calls back the matching `Visit` overload (double dispatch), so each knight type has its own behavior in each province without type checks inside `Province`.
- **Status objects.** Province state (`Royal`, `Neutral`, `Enemy`) is modelled as singleton classes behind an abstract `ProvinceStatus`, instead of an enum with `switch` statements.
- **Template-style knights.** The abstract `Knight` holds shared behavior (damage, healing, retreat, movement); subclasses define only what differs: the wounded threshold, the heal amount and how they fight.

## Credits

`TextFileReader.cs` is a helper provided by the course (author: Gregorics Tibor).
