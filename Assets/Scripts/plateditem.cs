using UnityEngine;

public class plateditem : MonoBehaviour
{
    public int plateIndex;
    public int value;

    public void RemoveFromPlate()
    {
        gameflow.plateValue[plateIndex] -= value;
        Destroy(gameObject);
    }
}
