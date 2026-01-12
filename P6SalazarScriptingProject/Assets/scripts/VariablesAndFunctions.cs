using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariablesAndFunctions : MonoBehaviour
{ 
    //create an integer variable
    int myint = 5;

    // Start is called before the first frame update
    void Start()
    {
        //run the variable thtought my function
        myint = MultiplyByTwo(myint);
        //display the result in the console
        Debug.Log(myint);
    }

    // Update is called once per frame
    void Update()
    {
    }

    // Move MultiplyByTwo outside of Update and make it a method of the class
    int MultiplyByTwo(int number)
    {
        //create rusults variable
        int result = number * 2;
        //return the result
        return result;
    }
}