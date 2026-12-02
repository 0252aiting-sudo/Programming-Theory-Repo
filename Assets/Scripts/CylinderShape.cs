using UnityEngine;

// INHERITANCE
public class CylinderShape : Shape
{
    // POLYMORPHISM
    public override string GetShapeName()
    {
        return "Cylinder";
    }

    public override int GetPoints()
    {
        return 25;
    }
}
