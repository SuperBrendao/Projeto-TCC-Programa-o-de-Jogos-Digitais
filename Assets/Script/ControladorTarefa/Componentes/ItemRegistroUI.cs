using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemRegistroUI : MonoBehaviour
{
    [Header("Componentes de UI")]
    [SerializeField] private TextMeshProUGUI textoTarefa;
    [SerializeField] private TMP_Dropdown dropdownRespostas;

    public Get_RespostaControlador DadosControlador { get; private set; }
    public string RespostaSelecionada { get; private set; }

    public void Configurar(Get_RespostaControlador controlador)
    {
        DadosControlador = controlador;

        // 1. Exibe o texto da tarefa no registro
        textoTarefa.text = controlador.NomeTarefaNoRegistro;

        // 2. Limpa opções antigas e preenche o TMP_Dropdown com as respostas possíveis
        dropdownRespostas.ClearOptions();
        List<string> opcoes = controlador.Get_RespostasPossiveis;

        if (opcoes != null && opcoes.Count > 0)
        {
            dropdownRespostas.AddOptions(opcoes);
            dropdownRespostas.value = 0;
            dropdownRespostas.RefreshShownValue();

            // Armazena o valor padrão (índice 0) caso o jogador não altere o dropdown
            RespostaSelecionada = opcoes[0];
        }

        // 3. Armazena o novo item sempre que o usuário selecionar outra opção
        dropdownRespostas.onValueChanged.RemoveAllListeners();
        dropdownRespostas.onValueChanged.AddListener(OnValorDropdownAlterado);
    }

    private void OnValorDropdownAlterado(int indiceSelecionado)
    {
        if (DadosControlador == null) return;

        List<string> opcoes = DadosControlador.Get_RespostasPossiveis;
        if (indiceSelecionado >= 0 && indiceSelecionado < opcoes.Count)
        {
            RespostaSelecionada = opcoes[indiceSelecionado];
        }
    }

    // Método utilitário para conferir se a opção armazenada bate com a resposta correta
    public bool VerificarAcerto()
    {
        return DadosControlador != null && RespostaSelecionada == DadosControlador.Get_RespostaCorreta;
    }
}