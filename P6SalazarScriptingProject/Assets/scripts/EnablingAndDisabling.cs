using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnablingAndDisabling : MonoBehaviour
{
   private Light mylight;

    void Start()
    {
       mylight = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
      if (Input.GetKeyDown(KeyCode.L))
      {
         mylight.enabled = !mylight.enabled;
        }
    }
}
