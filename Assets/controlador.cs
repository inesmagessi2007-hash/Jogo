
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class controlador : MonoBehaviour
{
    public GameObject fim;

    public void passou()
    {
        Debug.Log("PASSOU DE NIVEL");
        fim.SetActive(true);
    }

    public void acabou()
    {
        reiniciar();
    }

    public void reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }

    public void proximoNivel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Nivel 2");
    }
}

