using UnityEngine;

/// <summary>
/// Gera obstáculos em posições aleatórias acima do chão, repetidamente.
/// </summary>
public class Spawner : MonoBehaviour
{
    // ARRASTAR NO INSPECTOR: solte aqui o prefab do Obstaculo.
    [Tooltip("Prefab do obstáculo a ser instanciado. Arraste o prefab Obstaculo aqui.")]
    public GameObject obstaculoPrefab;

    // ARRASTAR NO INSPECTOR: ajuste os valores numéricos no Inspector.
    [Tooltip("Intervalo (em segundos) entre cada spawn.")]
    public float intervalo = 1f;

    [Tooltip("Altura (Y) em que os obstáculos surgem.")]
    public float alturaSpawn = 12f;

    [Tooltip("Limite de spawn no eixo X (espalha os obstáculos pela largura do chão).")]
    public float limiteX = 9f;

    [Tooltip("Limite de spawn no eixo Z (espalha os obstáculos pelo comprimento do chão).")]
    public float limiteZ = 9f;

    void Start()
    {
        // Começa a spawnar após 1s e repete a cada "intervalo" segundos.
        InvokeRepeating(nameof(Spawnar), 1f, intervalo);
    }

    void Spawnar()
    {
        if (obstaculoPrefab == null)
        {
            return;
        }

        // Posição aleatória sobre o chão, na altura definida.
        Vector3 posicao = new Vector3(
            Random.Range(-limiteX, limiteX),
            alturaSpawn,
            Random.Range(-limiteZ, limiteZ)
        );

        Instantiate(obstaculoPrefab, posicao, Quaternion.identity);
    }
}
