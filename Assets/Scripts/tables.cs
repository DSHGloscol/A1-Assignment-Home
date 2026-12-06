using System.Collections.Generic;
using UnityEngine;

public static class tables
{
    static Vector3[] spots =
    {
        // Left (0-5)
        new Vector3(-2.4f, 0.8f, 7.25f), new Vector3(-4.25f, 0.8f, 7.25f),
        new Vector3(-4.25f, 0.8f, 4.75f), new Vector3(-2.4f, 0.8f, 4.75f),
        new Vector3(-2.4f, 0.8f, 2.25f), new Vector3(-4.25f, 0.8f, 2.25f),

        // Right (6-11)
        new Vector3(3.25f, 0.8f, 2.25f), new Vector3(5.25f, 0.8f, 2.25f),
        new Vector3(5.25f, 0.8f, 4.75f), new Vector3(3.25f, 0.8f, 4.75f),
        new Vector3(3.25f, 0.8f, 7.25f), new Vector3(5.25f, 0.8f, 7.25f)
    };

    static bool[] taken = new bool[12];

    public static void Reset()
    {
        taken = new bool[12];
    }

    public static void Release(Vector3 spot)
    {
        for (int i = 0; i < spots.Length; i++)
        {
            if (spots[i] == spot) taken[i] = false;
        }
    }

    // plate 0 = left tables, plate 1 = any table, plate 2 = right tables
    public static Vector3 Claim(int plate)
    {
        int start = 0, end = 12;
        if (plate == 0) end = 6;
        if (plate == 2) start = 6;

        List<int> free = new List<int>();
        for (int i = start; i < end; i++)
        {
            if (!taken[i]) free.Add(i);
        }

        int pick = free[Random.Range(0, free.Count)];
        taken[pick] = true;
        return spots[pick];
    }
}