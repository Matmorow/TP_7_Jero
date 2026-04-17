using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    string variable1 = "Hola";
    float variable2 = 0.5f;
    int variable3 = 7;
    bool variable4 = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(variable1);
        Debug.Log(variable2);
        Debug.Log(variable3);
        Debug.Log(variable4);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
