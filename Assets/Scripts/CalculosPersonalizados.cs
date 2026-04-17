using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float Num1 ;
    public float Num2 ;
    float suma;
    float resta;
    float division;
    float multiplicacion;
    // Start is called before the first frame update
    void Start()
    {
        suma = Num1 + Num2;
        resta = Num1 - Num2;
        division = Num1 / Num2;
        multiplicacion = Num1 * Num2;
        Debug.Log("La suma es " + suma);
        Debug.Log("La resta es " + resta);
        Debug.Log("La division es " + division);
        Debug.Log("La multiplicacion es " + multiplicacion);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
