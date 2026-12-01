using UnityEngine;

// ABSTRACTION
public abstract class Shape : MonoBehaviour
{
    public abstract string GetShapeName();

    public abstract int GetPoints();
}
