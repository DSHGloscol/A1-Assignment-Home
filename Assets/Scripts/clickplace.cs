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
        if (gameObject.name == "bunBottom")
            Instantiate(cloneObj, new Vector3(0, .58f, 0), cloneObj.rotation);

        if (gameObject.name == "bunTop")
            Instantiate(cloneObj, new Vector3(0, .66f, 0), cloneObj.rotation);

        if (gameObject.name == "Cheese")
            Instantiate(cloneObj, new Vector3(0, .60f, -.05f), cloneObj.rotation);

        if (gameObject.name == "Bacon")
        {
            Instantiate(cloneObj, new Vector3(-.1f, .62f, 0), cloneObj.rotation);
            Instantiate(cloneObj, new Vector3(.1f, .62f, 0), cloneObj.rotation);
        }

        gameflow.plateValue += foodValue;
        Debug.Log(gameflow.plateValue + "  " + gameflow.orderValue);
    }

}
