using UnityEngine;
using UnityEngine.SceneManagement
    ;
public class ControladoDeCena : MonoBehaviour
{
    public void IniciarJogo(string nome)
    {
        SceneManager.LoadScene(nome);

    }
    public void FecharJogo()
    {
        Application.Quit();
    }
}
