using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class meatcon : MonoBehaviour
{
    public Transform cloneObj;

    void Start()
    {

    }


    void Update()
    {

    }

    private Vector3[] panSpots =
    {
    new Vector3(.205f, .845f, -.9f),   // pan 1
    new Vector3(-.125f, .845f, -.9f)   // pan 2
};

    private void OnMouseDown()
    {
        if (gameObject.name != "Cutlet") return;

        foreach (Vector3 spot in panSpots)
        {
            if (!PanOccupied(spot))
            {
                Instantiate(cloneObj, spot, cloneObj.rotation);
                return; // only one piece per click
            }
        }
        // Both pans full: do nothing
    }

    private bool PanOccupied(Vector3 spot)
    {
        foreach (cookmove meat in FindObjectsByType<cookmove>())
        {
            if (!meat.isPlaced && Vector3.Distance(meat.transform.position, spot) < 0.05f)
                return true;
        }
        return false;
    }
}
