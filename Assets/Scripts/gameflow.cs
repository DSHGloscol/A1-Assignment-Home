using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameflow : MonoBehaviour
{
    // 10000 is top bun, 2000 is meat, 100 is bacon, 10 is cheese, 1 is bottom bun
    public static int[] orderValue = {11111, 10001, 12001};
    public static int[] plateValue = { 0, 0, 0 };
    public static float[] orderTimer = { 60, 60, 60 };

    public static int plateNum = 0;
    public static float plateXpos = 0;

    public Transform plateSelector;

    public MeshRenderer[] currentPic;

    public Texture[] orderPics;

    public static float emptyPlateNow = -1;

    public static float totalCash = 0;

    void Start()
    {
        // Reset static values so every playtest starts fresh
        plateNum = 0;
        plateXpos = 0;
        plateValue = new int[] { 0, 0, 0 };
        orderTimer = new float[] { 60, 60, 60 };
        emptyPlateNow = -1;
        totalCash = 0;

        for (int rep = 0; rep < 3; rep+=1)
        {
            if (orderValue[rep] == 11001)
                currentPic[rep].GetComponent <MeshRenderer>().material.mainTexture = orderPics[0];

            if (orderValue[rep] == 11011)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[1];

            if (orderValue[rep] == 11101)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[2];

            if (orderValue[rep] == 11111)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[3];

            if (orderValue[rep] == 12001)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[4];

            if (orderValue[rep] == 12011)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[5];

            if (orderValue[rep] == 12101)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[6];

            if (orderValue[rep] == 12111)
                currentPic[rep].GetComponent<MeshRenderer>().material.mainTexture = orderPics[7];
        }
    }


    void Update()
    {
        if (Input.GetKeyDown("tab"))
        {
            plateNum += 1;
            plateXpos += .5f;

            if (plateNum > 2)
            {
                plateNum = 0;
                plateXpos = 0;
            }
        }

    orderTimer[0] -= Time.deltaTime;
        orderTimer[1] -= Time.deltaTime;
        orderTimer[2] -= Time.deltaTime;

        plateSelector.transform.position = new Vector3(plateXpos, 0.9875f, 0);
    }
}
