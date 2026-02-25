using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BottomRunButton : MonoBehaviour
{
    public void Run()
    {
        SceneManager.LoadScene("Dev_Map");
    }
}
