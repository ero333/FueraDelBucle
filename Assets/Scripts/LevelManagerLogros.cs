using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManagerLogros : MonoBehaviour
{
    public void CargarEscenaInstantanea(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
    }
}
