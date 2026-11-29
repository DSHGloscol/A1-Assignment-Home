using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class removefood : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((gameflow.emptyPlateNow>transform.position.x-.4f) && (gameflow.emptyPlateNow<transform.position.x+ .4f))
        {
            Destroy(gameObject);
        }
    }
}
