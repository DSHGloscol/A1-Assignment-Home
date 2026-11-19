using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cookmove : MonoBehaviour
{
    public Color cookedColor = new Color(0.45f, 0.22f, 0.06f);

    private int foodValue = 0;
    private MeshRenderer meatMat;
    private bool isCooked = false;

    void Start()
    {
        meatMat = GetComponentInChildren<MeshRenderer>();
        StartCoroutine(cookTimer());
    }

    private void OnMouseDown()
    {
        if (isCooked)
        {
            transform.position = new Vector3(0, .66f, 0);
            gameflow.plateValue += foodValue;
            isCooked = false;
        }
    }

    IEnumerator cookTimer()
    {
        yield return new WaitForSeconds(10);
        foodValue = 1000;
        isCooked = true;

        if (meatMat != null)
        {
            meatMat.material.color = cookedColor;
        }
    }
}
