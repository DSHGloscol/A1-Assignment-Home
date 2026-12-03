using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cookmove : MonoBehaviour
{
    public Color cookedColor = new Color(0.45f, 0.22f, 0.06f);

    private int foodValue = 0;
    private MeshRenderer meatMat;
    private string stillcooking = "y";

    void Start()
    {
        meatMat = GetComponentInChildren<MeshRenderer>();
        StartCoroutine(cookTimer());
    }

    void Update()
    {

    }

    private void OnMouseDown()
    {
        GetComponent<Transform>().position = new Vector3(gameflow.plateXpos, 1.03f, 0);
        gameflow.plateValue[gameflow.plateNum] += foodValue;
        stillcooking = "n";
    }

    IEnumerator cookTimer()
    {
        yield return new WaitForSeconds(10);
        foodValue = 1000;
        if (stillcooking == "y")
            meatMat.material.color = new Color(0.45f, 0.22f, 0.06f);
    }
}
