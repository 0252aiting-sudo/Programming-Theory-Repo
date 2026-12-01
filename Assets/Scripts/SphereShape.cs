using UnityEngine;

// INHERITANCE
public class SphereShape : Shape
{
    // POLYMORPHISM
    public override string GetShapeName()
    {
        return "Sphere";
    }

    public override int GetPoints()
    {
        return 15;
    }
}
