using UnityEngine;

// INHERITANCE
public class CapsuleShape : Shape
{
    // POLYMORPHISM
    public override string GetShapeName()
    {
        return "Capsule";
    }

    public override int GetPoints()
    {
        return 20;
    }
}
