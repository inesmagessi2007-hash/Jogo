using UnityEngine;
public class aumentar : MonoBehaviour
{
    private void OnCollisionEnter(Collision quem)
    {
        if (quem.gameObject.tag == "Mau" )
        {
            transform.localScale += new Vector3(0.1f, 0.1f, 0.1f);
        }
    }
}
