using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_pasword_manager : MonoBehaviour
{
    public TextMeshProUGUI TxtResultadoContraTexto;
     public GameObject txtResultadocontra;
     public TMP_InputField InputPassword;
    // Start is called before the first frame update
    void Start()
    {
      txtResultadocontra.SetActive(false);
    }


    public void validatepassword()
    {
        TxtResultadoContraTexto.text = InputPassword.text;
        txtResultadocontra.SetActive(true);
    }
}
