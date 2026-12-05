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
            gameflow.totalCash += gameflow.orderTimer[thisPlate] * .10f;
        }
        else
        {
            Debug.Log("incorrect: built " + built + ", ordered " + ordered);
        }
    }
}