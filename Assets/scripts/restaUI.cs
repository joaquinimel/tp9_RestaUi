using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class restaUI : MonoBehaviour
{
    public TMP_InputField input_num1;
    public TMP_InputField input_num2;
    public TextMeshProUGUI txt_resultado;


    // Start is called before the first frame update
    void Start()
    {
         
    }


    // Update is called once per frame
    public void mostrarResultado()
    {
        int num1 = int.Parse(input_num1.text);
        int num2 = int.Parse(input_num2.text);
 
        txt_resultado.text = (num1 - num2).ToString();


        
    }
}


