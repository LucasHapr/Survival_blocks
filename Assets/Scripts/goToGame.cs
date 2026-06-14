using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Troca de cena. Usado pelo botão "Jogar" do menu.
/// </summary>
public class goToGame : MonoBehaviour
{
    /// <summary>
    /// Carrega a cena pelo nome. No OnClick do botão, passe "game".
    /// </summary>
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
