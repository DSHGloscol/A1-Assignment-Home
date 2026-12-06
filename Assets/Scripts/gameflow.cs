using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gameflow : MonoBehaviour
{
    // 10000 is top bun, 1000 is meat, 100 is bacon, 10 is cheese, 1 is bottom bun
    public static int[] orderValue = {11111, 10001, 12001};
    public static int[] plateValue = { 0, 0, 0 };
    public static float[] orderTimer = { 60, 60, 60 };

    // The burgers that can be ordered. Keep this in the SAME order as orderPics
    public static int[] possibleOrders = { 11001, 11011, 11101, 11111 };

    public static int plateNum = 0;
    public static float plateXpos = 0;

    public Transform plateSelector;

    public MeshRenderer[] currentPic;

    public Texture[] orderPics;

    public static float emptyPlateNow = -1;

    public static float totalCash = 0;

    public static gameflow instance;

    public Texture nothingPic;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        plateNum = 0;
        plateXpos = 0;
        plateValue = new int[] { 0, 0, 0 };
        orderValue = new int[] { -1, -1, -1 };
        orderTimer = new float[] { 60, 60, 60 };
        emptyPlateNow = -1;
        totalCash = 0;
        tables.Reset();

        // Panes stay hidden until a customer orders
        for (int plate = 0; plate < 3; plate++)
        {
            currentPic[plate].enabled = false;
        }
    }


    public void NewOrder(int plate)
    {
        int pick = Random.Range(0, possibleOrders.Length);

        orderValue[plate] = possibleOrders[pick];
        orderTimer[plate] = 60;
        currentPic[plate].enabled = true;
        currentPic[plate].material.mainTexture = orderPics[pick];
    }

    public void ClearOrder(int plate)
    {
        orderValue[plate] = -1;

        if (nothingPic != null)
            currentPic[plate].material.mainTexture = nothingPic;
        else
            currentPic[plate].enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown("tab"))
        {
            plateNum += 1;
            plateXpos += .75f;

            if (plateNum > 2)
            {
                plateNum = 0;
                plateXpos = 0;
            }
        }

        for (int i = 0; i < orderTimer.Length; i++)
        {
            if (orderValue[i] > 0)
                orderTimer[i] = Mathf.Max(0, orderTimer[i] - Time.deltaTime);
        }

        plateSelector.transform.position = new Vector3(plateXpos, 0.9875f, 0);
    }
}
