using UnityEngine;

// INHERITANCE
public class CubeShape : Shape
{
    // POLYMORPHISM
    public override string GetShapeName()
    {
        return "Cube";
    }

    public override int GetPoints()
    {
        return 10;
    }
}
