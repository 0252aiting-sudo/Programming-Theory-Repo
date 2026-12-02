using UnityEngine;

// INHERITANCE
public class QuadShape : Shape
{
    // POLYMORPHISM
    public override string GetShapeName()
    {
        return "Quad";
    }

    public override int GetPoints()
    {
        return 30;
    }
}