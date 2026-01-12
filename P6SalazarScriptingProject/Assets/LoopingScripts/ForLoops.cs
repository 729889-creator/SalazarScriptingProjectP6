using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForLoops : MonoBehaviour
{
    public int numenimies = 3;
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 1; i < numenimies; i++)
        {
            Debug.Log("creating enemy number" + i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
