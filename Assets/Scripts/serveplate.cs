using UnityEngine;

public class serveplate : MonoBehaviour
{
    public int thisPlate; // 0, 1 or 2, set in the Inspector

    private void OnMouseDown()
    {
        int built = gameflow.plateValue[thisPlate];
        int ordered = gameflow.orderValue[thisPlate];

        if (built == ordered)
        {
            Debug.Log("correct " + gameflow.orderTimer[thisPlate]);
            gameflow.totalCash += Mathf.Max(0, gameflow.orderTimer[thisPlate]) * .10f;
            foreach (customer c in FindObjectsByType<customer>())
            {
                if (c.plateIndex == thisPlate)
                    c.OrderServed();
            }
            foreach (cookmove meat in FindObjectsByType<cookmove>())
            {
                if (meat.isPlaced && meat.plateIndex == thisPlate)
                    meat.RemoveFromPlate();
            }

            foreach (plateditem item in FindObjectsByType<plateditem>())
            {
                if (item.plateIndex == thisPlate)
                    item.RemoveFromPlate();
            }

            gameflow.plateValue[thisPlate] = 0;
        }
        else
        {
            Debug.Log("incorrect: built " + built + ", ordered " + ordered);
        }
    }
}