using UnityEngine;

public class jogar : MonoBehaviour
{
    public GameObject inicio;

    void Start()
    {
        Time.timeScale = 0;
    }

    public void comecar()
    {
        inicio.SetActive(false);
        Time.timeScale = 1;
    }
}



