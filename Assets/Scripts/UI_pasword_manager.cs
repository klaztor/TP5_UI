using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_pasword_manager : MonoBehaviour
{
     public GameObject txtResultadocontra;
    // Start is called before the first frame update
    void Start()
    {
      txtResultadocontra.SetActive(false);
    }


    public void validatepassword()
    {
        txtResultadocontra.SetActive(true);
    }
}
