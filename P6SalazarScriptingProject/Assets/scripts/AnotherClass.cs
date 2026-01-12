using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnotherClass : MonoBehaviour
{
    public int myInt;
    public int bannanas;
    public int apples; // Added to fix CS1061

    private int Stapler;
    private int stelotape;
    private int answer;

    // Added to fix CS1061
    public void FruitMachine(int a, int b)
    {
        // Example implementation
        Debug.Log("FruitMachine called with: " + a + ", " + b);
        int answer = a + b;
        Debug.Log("The answer is: " + answer);
    }

    private void OfficeSort (int a )
    {
    }

    private void Update()
    {
    }
}
