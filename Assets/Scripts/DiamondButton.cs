using UnityEngine.SceneManagement;
using UnityEngine;

public class DiamondButton : MonoBehaviour
{
    void OnMouseDown()
    {
        SceneManager.LoadScene("Credits"); 
    }
}

