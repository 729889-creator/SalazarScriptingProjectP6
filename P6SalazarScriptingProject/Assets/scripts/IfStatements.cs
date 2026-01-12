using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IfStatements : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        float coffeeTemperature = 85.0f;
        float hotlimitTemperature = 60.0f;
        float coldlimitTemperature = 30.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            float coffeeTemperature = 85.0f;
            float hotlimitTemperature = 60.0f;
            float coldlimitTemperature = 30.0f;
            if(coffeeTemperature > hotlimitTemperature)
            {
                Debug.Log("The coffee is too hot");
            }
            else if(coffeeTemperature < coldlimitTemperature)
            {
                Debug.Log("The coffee is too cold");
            }
            else
            {
                Debug.Log("The coffee is just right");
            }
        }
    }
}
