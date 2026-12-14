using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clickplace : MonoBehaviour
{
    public Transform cloneObj;
    public int foodValue;


    void Start()
    {

    }


    void Update()
    {

    }

    private void OnMouseDown()
    {
        float x = gameflow.plateXpos;
        int plate = gameflow.plateNum;

        // Already on this plate? Ignore the click
        if (AlreadyOnPlate(plate)) return;

        if (gameObject.name == "bunBottom")
            Spawn(new Vector3(x, 1.025f, 0), plate, foodValue);

        if (gameObject.name == "bunTop")
            Spawn(new Vector3(x, 1.045f, 0), plate, foodValue);

        if (gameObject.name == "Cheese")
            Spawn(new Vector3(x, 1.035f, 0), plate, foodValue);

        if (gameObject.name == "Bacon")
        {
            // Two strips, but the value is only counted once (on the first strip)
            Spawn(new Vector3(x - 0.02f, 1.04f, 0), plate, foodValue);
            Spawn(new Vector3(x + 0.02f, 1.04f, 0), plate, 0);
        }

        Debug.Log(gameflow.plateValue[plate] + " " + gameflow.orderValue[plate]);
    }

    private bool AlreadyOnPlate(int plate)
    {
        foreach (plateditem item in FindObjectsByType<plateditem>())
        {
            if (item.plateIndex == plate && item.ingredient == gameObject.name)
                return true;
        }
        return false;
    }

    private void Spawn(Vector3 position, int plate, int value)
    {
        Transform clone = Instantiate(cloneObj, position, cloneObj.rotation);

        plateditem item = clone.gameObject.AddComponent<plateditem>();
        item.plateIndex = plate;
        item.value = value;
        item.ingredient = gameObject.name;

        gameflow.plateValue[plate] += value;
    }
}