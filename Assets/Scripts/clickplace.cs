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
            Instantiate(cloneObj, new Vector3(gameflow.plateXpos, 0.00f, 0), cloneObj.rotation);

        if (gameObject.name == "bunTop")
            Instantiate(cloneObj, new Vector3(gameflow.plateXpos, 0.08f, 0), cloneObj.rotation);

        if (gameObject.name == "Cheese")
            Instantiate(cloneObj, new Vector3(gameflow.plateXpos, 0.05f, 0), cloneObj.rotation);

        if (gameObject.name == "Bacon")
        {
            Instantiate(cloneObj, new Vector3(gameflow.plateXpos - 0.02f, 0.06f, 0), cloneObj.rotation);
            Instantiate(cloneObj, new Vector3(gameflow.plateXpos + 0.02f, 0.06f, 0), cloneObj.rotation);
        }

        gameflow.plateValue[gameflow.plateNum] += foodValue;
        Debug.Log(gameflow.plateValue[gameflow.plateNum] + " " + gameflow.orderValue[gameflow.plateNum]);
    }

}
