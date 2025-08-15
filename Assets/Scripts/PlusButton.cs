using UnityEngine.SceneManagement;
using UnityEngine;

public class PlusButton : MonoBehaviour
{ void OnMouseDown()
    {
        SceneManager.LoadScene("Currency");
    }
}
