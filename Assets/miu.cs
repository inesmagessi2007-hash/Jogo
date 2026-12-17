using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class miu : MonoBehaviour
{
    public Rigidbody variavel;
    public TMP_Text vida;
    public TMP_Text pontos;
    public AudioSource som;
    public AudioClip sombom;
    public AudioClip sommau;

    public float velocidade = 10f;
    public float velocidadeLateral = 8f;
    public float suavidade = 5f;

    private bool recuar = false;

    void Update()
    {
        if (transform.position.y < -5)
        {
            FindAnyObjectByType<controlador>().reiniciar();
        }
    }

    void FixedUpdate()
    {
        float movimentoLateral = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            movimentoLateral = -velocidadeLateral;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            movimentoLateral = velocidadeLateral;
        }

        float velocidadeAtual = Mathf.Lerp(
            variavel.linearVelocity.x,
            movimentoLateral,
            suavidade * Time.fixedDeltaTime
        );

        float velocidadeFrente = recuar ? -5f : velocidade;

        variavel.linearVelocity = new Vector3(
            velocidadeAtual,
            variavel.linearVelocity.y,
            velocidadeFrente
        );
    }

    private void OnTriggerEnter(Collider quem)
    {
        if (quem.gameObject.tag == "Bom")
        {
            pontos.text = (int.Parse(pontos.text) + 10).ToString();
            som.PlayOneShot(sombom);
            Destroy(quem.gameObject);
        }
        if (quem.gameObject.name == "Cube")
        {
            FindAnyObjectByType<controlador>().passou();
        }
    }

    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag == "Mau")
        {
            if (int.Parse(vida.text) > 0)
            {
                vida.text = (int.Parse(vida.text) - 1).ToString();
                som.PlayOneShot(sommau);
            }

            if (int.Parse(vida.text) <= 0)
            {
                FindAnyObjectByType<controlador>().acabou();
                return;
            }

            recuar = true;
            CancelInvoke("continuar");
            Invoke("continuar", 0.3f);
        }
    }

    void continuar()
    {
        recuar = false;
    }
}


