using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla o tempo de sobrevivência, o placar e o estado de Game Over.
/// </summary>
public class GameManager : MonoBehaviour
{
    // ARRASTAR NO INSPECTOR: Text legado (UnityEngine.UI) que mostra o tempo atual.
    [Tooltip("Text que exibe o tempo de sobrevivência durante o jogo.")]
    public Text textoPontuacao;

    // ARRASTAR NO INSPECTOR: o painel (GameObject) que aparece no Game Over.
    [Tooltip("Painel de Game Over. Fica escondido até o jogador ser atingido.")]
    public GameObject painelGameOver;

    // ARRASTAR NO INSPECTOR: Text legado dentro do painel que mostra o tempo final.
    [Tooltip("Text dentro do painel de Game Over que mostra o tempo final.")]
    public Text textoFinal;

    private float tempo = 0f;
    private bool fimDeJogo = false;

    void Start()
    {
        // Garante que o jogo comece rodando e o painel escondido.
        Time.timeScale = 1f;
        tempo = 0f;
        fimDeJogo = false;

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(false);
        }
    }

    void Update()
    {
        // Enquanto o jogo não acabou, soma o tempo e atualiza o placar.
        if (fimDeJogo)
        {
            return;
        }

        tempo += Time.deltaTime;

        if (textoPontuacao != null)
        {
            textoPontuacao.text = "Tempo: " + tempo.ToString("F1") + "s";
        }
    }

    /// <summary>
    /// Encerra o jogo: mostra o painel, escreve o tempo final e congela o tempo.
    /// </summary>
    public void GameOver()
    {
        fimDeJogo = true;

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
        }

        if (textoFinal != null)
        {
            textoFinal.text = "Voce sobreviveu " + tempo.ToString("F1") + "s";
        }

        // Congela o jogo.
        Time.timeScale = 0f;
    }

    /// <summary>
    /// Reinicia a partida recarregando a cena ativa.
    /// </summary>
    public void Reiniciar()
    {
        // Volta o tempo ao normal antes de recarregar (senão a cena nova fica congelada).
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
