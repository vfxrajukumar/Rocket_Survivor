using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class QuitApplication : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
         Debug.Log("You Pushed Esc.");
         Application.Quit();
      }  
    }
}
