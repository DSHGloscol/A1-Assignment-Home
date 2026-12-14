using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cookmove : MonoBehaviour
{
    public Color cookedColor = new Color(0.45f, 0.22f, 0.06f);

    public int foodValue = 1000;
    private MeshRenderer meatMat;
    private bool isCooked = false;
    private AudioSource sizzle;

    public bool isPlaced = false;
    public int plateIndex = -1;

    void Start()
    {
        meatMat = GetComponentInChildren<MeshRenderer>();

        sizzle = GetComponent<AudioSource>();
        if (sizzle != null) sizzle.Play();

        StartCoroutine(cookTimer());
    }

    private void OnMouseDown()
    {
        // Ignore clicks if it's still raw or already on a plate
        if (!isCooked || isPlaced) return;

        transform.position = new Vector3(gameflow.plateXpos, 1.03f, 0);
        plateIndex = gameflow.plateNum;
        gameflow.plateValue[plateIndex] += foodValue;
        isPlaced = true;
    }

    public void RemoveFromPlate()
    {
        if (!isPlaced) return;
        isPlaced = false; // stops a second call in the same frame subtracting again
        gameflow.plateValue[plateIndex] -= foodValue;
        Destroy(gameObject);
    }

    IEnumerator cookTimer()
    {
        yield return new WaitForSeconds(6);
        if (sizzle != null) sizzle.Stop();
        meatMat.material.color = cookedColor;
        isCooked = true;
    }
}