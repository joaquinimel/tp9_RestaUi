 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class cuadradoUI : MonoBehaviour
{
    public TMP_InputField input_num1;
    public TextMeshProUGUI txt_resultado;


    // Start is called before the first frame update
    void Start()
    {
         
    }


    // Update is called once per frame
    public void ShowNumSquare()
    {
       int num1 = int.Parse(input_num1.text);
        txt_resultado.text = (num1 * num1).ToString();
    }
}


