using UnityEngine;

/// <summary>
/// Movimenta o jogador (um cubo) no plano XZ com o Input Manager antigo.
/// Detecta colisão com obstáculos e dispara o Game Over.
/// </summary>
public class Jogador : MonoBehaviour
{
    // ARRASTAR NO INSPECTOR: ajuste os valores numéricos no Inspector.
    [Tooltip("Velocidade de movimento do jogador.")]
    public float velocidade = 8f;

    [Tooltip("Limite máximo de deslocamento no eixo X (metade da largura do chão).")]
    public float limiteX = 9f;

    [Tooltip("Limite máximo de deslocamento no eixo Z (metade do comprimento do chão).")]
    public float limiteZ = 9f;

    // ARRASTAR NO INSPECTOR: solte aqui o objeto que tem o componente GameManager.
    [Tooltip("Referência ao GameManager da cena. Arraste o objeto GameManager aqui.")]
    public GameManager gameManager;

    void Update()
    {
        // Lê os eixos do Input Manager antigo (W A S D / setas).
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Movimento no plano XZ (vista de cima).
        Vector3 movimento = new Vector3(horizontal, 0f, vertical) * velocidade * Time.deltaTime;
        transform.position += movimento;

        // Mantém o jogador dentro dos limites do chão.
        float x = Mathf.Clamp(transform.position.x, -limiteX, limiteX);
        float z = Mathf.Clamp(transform.position.z, -limiteZ, limiteZ);
        transform.position = new Vector3(x, transform.position.y, z);
    }

    void OnTriggerEnter(Collider other)
    {
        // Se encostou em um obstáculo, é Game Over.
        if (other.CompareTag("Obstaculo"))
        {
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }
}
