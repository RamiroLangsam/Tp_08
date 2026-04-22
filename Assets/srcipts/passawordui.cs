using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class passawordui : MonoBehaviour
{
    public TextMeshProUGUI txt_resultado;
    // Start is called before the first frame update
    void Start()
    {
        CheckPassword();
    }
 public void CheckPassword()
 {
  txt_resultado.text = "Acá va el resultado";
 }
}
