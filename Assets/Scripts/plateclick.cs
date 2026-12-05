using UnityEngine;

public class plateclick : MonoBehaviour
{
    public int plateIndex; // set to 0, 1 or 2 in the Inspector

    private void OnMouseDown()
    {
        foreach (cookmove meat in FindObjectsByType<cookmove>())
        {
            if (meat.isPlaced && meat.plateIndex == plateIndex)
                meat.RemoveFromPlate();
        }

        foreach (plateditem item in FindObjectsByType<plateditem>())
        {
            if (item.plateIndex == plateIndex)
                item.RemoveFromPlate();
        }
    }
}