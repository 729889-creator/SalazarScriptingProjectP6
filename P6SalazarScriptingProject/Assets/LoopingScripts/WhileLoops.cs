using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhileLoops : MonoBehaviour
{
    public int cupsinthesink = 4;
    // Start is called before the first frame update
    void Start()
    {
      while (cupsinthesink > 0)
        {
          Debug.Log("Ive washed a cup");
          cupsinthesink--;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
