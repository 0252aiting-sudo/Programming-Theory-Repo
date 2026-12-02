using UnityEngine;

// ABSTRACTION
public abstract class Shape : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    public abstract string GetShapeName();

    public abstract int GetPoints();

    private void OnMouseDown()
    {
        Debug.Log("Shape Clicked: " + GetShapeName());

        if (gameManager == null)
        {
            Debug.LogError("GameManager is not assigned to " + gameObject.name);
            return;
        }

        gameManager.CheckShape(this);
    }

    public void MoveToRandomPosition(float mapRange)
    {
        float randomX = Random.Range(-mapRange, mapRange);
        float randomZ = Random.Range(-mapRange, mapRange);

        transform.position = new Vector3(
            randomX,
            transform.position.y,
            randomZ
        );
    }
}
