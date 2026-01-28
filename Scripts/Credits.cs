using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Credits : MonoBehaviour
{
    //Keert terug naar het titelscherm
    public void OnReturnButton()
    {
        SceneManager.LoadScene(0);
    }

}
