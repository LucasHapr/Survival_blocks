using UnityEngine;

/// <summary>
/// Faz o obstáculo cair e se autodestruir quando passa do chão.
/// </summary>
public class Obstaculo : MonoBehaviour
{
    // ARRASTAR NO INSPECTOR: ajuste a velocidade de queda no Inspector (ou no prefab).
    [Tooltip("Velocidade com que o obstáculo cai.")]
    public float velocidadeQueda = 6f;

    void Update()
    {
        // Cai continuamente para baixo.
        transform.Translate(Vector3.down * velocidadeQueda * Time.deltaTime);

        // Quando passa do chão, destrói para liberar memória.
        if (transform.position.y < -2f)
        {
            Destroy(gameObject);
        }
    }
}
