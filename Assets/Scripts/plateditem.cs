using UnityEngine;

public class plateditem : MonoBehaviour
{
    public int plateIndex;
    public int value;
    public string ingredient;   // new: "bunTop", "Cheese", etc.

    private bool removed = false;

    public void RemoveFromPlate()
    {
        if (removed) return;
        removed = true;
        gameflow.plateValue[plateIndex] -= value;
        Destroy(gameObject);
    }
}