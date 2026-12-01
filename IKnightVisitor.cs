namespace Kingdom;

public interface IKnightVisitor
{
    void Visit(CarefulKnight knight);
    void Visit(BraveKnight knight);
    void Visit(DaringKnight knight);
}
