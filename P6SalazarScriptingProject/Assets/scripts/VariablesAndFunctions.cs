using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariablesAndFunctions : MonoBehaviour
{ 
    //create an integer variable
      int my int = 5;

    // Start is called before the first frame update
    void Start()
    {
       //run the variable thtought my function
        myInt = MultiplyByTwo(myInt);
       //display the result in the console
        Debug.Log(myInt);
    }

    // Update is called once per frame
    void Update()
    {
        int MultiplyByTwo(int number)
        {
            //create rusults variable
            int result = number * 2;
            //return the result
            return result;
        }
    }
}