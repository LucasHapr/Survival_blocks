# Survival Blocks

Jogo 3D de sobrevivência feito em Unity. Você controla um bloco que se move pelo chão (em vista de cima) e precisa desviar dos cubos que despencam do céu em posições aleatórias. O objetivo é simples e viciante: **sobreviver o máximo de tempo possível**. Quanto mais tempo você aguentar sem ser atingido, maior é a sua pontuação — e o ritmo de obstáculos não dá trégua.

O jogo conta com um placar em tempo real exibindo os segundos de sobrevivência, uma tela de **Game Over** que mostra o tempo final alcançado e a opção de reiniciar a partida instantaneamente para tentar bater o próprio recorde.

---

## 🎮 Instruções de jogabilidade

O movimento usa o Input Manager clássico da Unity (`Input.GetAxis`), portanto funciona tanto com as teclas **WASD** quanto com as **setas direcionais**:

| Ação | Teclas |
|------|--------|
| Mover para a esquerda / direita | `A` / `D` ou `←` / `→` (eixo **Horizontal**) |
| Mover para frente / trás | `W` / `S` ou `↑` / `↓` (eixo **Vertical**) |

- O bloco se desloca no plano **XZ** (vista superior) e fica **limitado às bordas do chão**, sem poder sair da arena.
- **Encostar em qualquer obstáculo** (cubo que cai) resulta em **Game Over** imediato.
- Sobreviva o máximo de tempo para aumentar sua pontuação!

---

## 🖼️ Capturas de tela

### Menu
![Menu](docs/menu.jpg)

### Gameplay
![Gameplay](docs/gameplay.jpg)

### Game Over
![Game Over](docs/gameover.jpg)

---

## 🛠️ Funcionalidades desenvolvidas

### 1. Spawner aleatório de obstáculos

O `Spawner` é responsável por gerar continuamente os cubos que o jogador precisa evitar. Usando `InvokeRepeating`, ele instancia o prefab do obstáculo em intervalos regulares (configuráveis no Inspector). Cada obstáculo nasce em uma **posição aleatória** dentro dos limites do chão (`Random.Range` nos eixos X e Z) e numa altura fixa acima da arena, criando o efeito de cubos caindo de pontos imprevisíveis. Isso garante que cada partida seja diferente e mantém o desafio sempre fresco.

```csharp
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
```

![Gameplay](docs/gameplay.jpg)

---

### 2. Pontuação por tempo e Game Over

O `GameManager` controla o estado geral da partida. A cada frame ele acumula o tempo de sobrevivência (`Time.deltaTime`) e atualiza o placar na tela. Quando o jogador é atingido por um obstáculo, o método público `GameOver()` é chamado: ele ativa o painel de Game Over, exibe o **tempo final** sobrevivido e congela o jogo definindo `Time.timeScale = 0f`. Há ainda o método `Reiniciar()`, que recarrega a cena atual para começar uma nova partida (restaurando o `timeScale` para não deixar a cena congelada).

```csharp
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
```

![Game Over](docs/gameover.jpg)

---

## 📦 Tecnologias

- **Engine:** Unity
- **Linguagem:** C#
- **Tipo:** Jogo 3D de sobrevivência (vista de cima)
