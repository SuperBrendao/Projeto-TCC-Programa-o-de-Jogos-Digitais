using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControladorRegistro : MonoBehaviour
{
    [Header("Configuração da UI")]
    [SerializeField] private GameObject TelaRegistro;
    [SerializeField] private Transform containerItens; // Arraste o "Content" do Scroll View aqui
    [SerializeField] private ItemRegistroUI prefabItemRegistro;
    [SerializeField] private ScrollRect scrollRect;    // Arraste o objeto "Scroll View" aqui
    [SerializeField] private Button botaoConfirmar;    // Arraste o "Botao_Confirmar" aqui


    [Header("Configuração da UI Nota")]
    [SerializeField] private TextMeshProUGUI TextMostarNota;
    [SerializeField] private GameObject CanvaMostarNota;
    [SerializeField] private Button botaoNota;

    private List<Get_RespostaControlador> Controladores = new List<Get_RespostaControlador>();
    private List<ItemRegistroUI> itensUIAtivos = new List<ItemRegistroUI>();


    private void Awake()
    {

        if (CanvaMostarNota != null) 
        {
            CanvaMostarNota.SetActive(false);
            botaoNota.onClick.RemoveAllListeners();
            botaoNota.onClick.AddListener(Fechar);
        }

        if (botaoConfirmar != null)
        {
            botaoConfirmar.onClick.RemoveAllListeners();
            botaoConfirmar.onClick.AddListener(ConfirmarRegistro);
        }
    }

    public void AdicionarControlador(Get_RespostaControlador controlador)
{
    if (controlador == null) return;

    Controladores.Add(controlador);

    if (prefabItemRegistro != null && containerItens != null)
    {
        ItemRegistroUI novoItem = Instantiate(prefabItemRegistro, containerItens);
        novoItem.Configurar(controlador);
        itensUIAtivos.Add(novoItem);

        // Move o botão para ser sempre o último filho do Content
        if (botaoConfirmar != null)
        {
            botaoConfirmar.transform.SetAsLastSibling();
        }

        ResetarPosicaoScroll();
    }
}

    public void ResetarControladores()
    {
        Controladores.Clear();

        foreach (var item in itensUIAtivos)
        {
            if (item != null)
                Destroy(item.gameObject);
        }
        itensUIAtivos.Clear();

        ResetarPosicaoScroll();
    }

    // Executado ao clicar no botão "Confirmar"
    public void ConfirmarRegistro()
    {
        int acertos = 0;

        foreach (var item in itensUIAtivos)
        {
            bool acertou = item.VerificarAcerto();
            if (acertou) acertos++;

            Debug.Log($"Tarefa: {item.DadosControlador.NomeTarefaNoRegistro} | " +
                      $"Escolhido: {item.RespostaSelecionada} | " +
                      $"Correto: {item.DadosControlador.Get_RespostaCorreta} | " +
                      $"Resultado: {(acertou ? "ACERTOU" : "ERROU")}");
        }

        if (TodasRespostasCorretas())
        {

            TextMostarNota.text = $"Registro aprovado! ({acertos}/{itensUIAtivos.Count})";
            Debug.Log($"Registro aprovado! ({acertos}/{itensUIAtivos.Count})");
            // Coloque aqui a chamada para encerrar/avançar o dia
        }
        else
        {
            TextMostarNota.text = $"Existem erros no registro. Acertos: {acertos}/{itensUIAtivos.Count}";
            Debug.Log($"Existem erros no registro. Acertos: {acertos}/{itensUIAtivos.Count}");
        }

        CanvaMostarNota.SetActive(true);
        TelaRegistro.SetActive(false); 
    }

    public Dictionary<string, string> Get_RespostasSelecionadas()
    {
        Dictionary<string, string> respostas = new Dictionary<string, string>();

        foreach (var item in itensUIAtivos)
        {
            respostas[item.DadosControlador.NomeTarefaNoRegistro] = item.RespostaSelecionada;
        }

        return respostas;
    }

    public bool TodasRespostasCorretas()
    {
        foreach (var item in itensUIAtivos)
        {
            if (!item.VerificarAcerto())
                return false;
        }
        return true;
    }

   private void ResetarPosicaoScroll()
{
    if (scrollRect == null || !gameObject.activeInHierarchy) return;

    StartCoroutine(AtualizarScrollNoProximoFrame());
}

private IEnumerator AtualizarScrollNoProximoFrame()
{
    yield return null; // Aguarda 1 frame para o VerticalLayoutGroup e ContentSizeFitter calcularem a altura real

    LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
    Canvas.ForceUpdateCanvases();
    scrollRect.verticalNormalizedPosition = 1f; // 1 = topo
}



    void OnEnable()
    {
        Time.timeScale = 0;
    }
    private void Fechar() 
    {
         Time.timeScale = 1;
        CanvaMostarNota.SetActive(false);
    }
}