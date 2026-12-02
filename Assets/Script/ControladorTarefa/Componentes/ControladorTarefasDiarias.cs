using System.Collections.Generic;
using UnityEngine;

public class ControladorTarefasDiarias : MonoBehaviour
{
    
     [SerializeField]
      private int dia;

     [SerializeField]
    private ControladorRegistro controladorRegistro;
    

     [SerializeField]
    private Lista_Quadro QuadroTarefas;


    [SerializeField]
    private List<GameObject> controladores;


    private List<GameObject> controladores_Dispoviveis;
    private List<GameObject> controladores_Ativos;

    private void Awake()
    {
        // Cria uma CÓPIA da lista para não modificar a original
        controladores_Dispoviveis = new List<GameObject>(controladores);



        foreach (var item in controladores_Dispoviveis)
            item.SetActive(false);

        // INICIALIZA a lista para evitar o NullReferenceException
        controladores_Ativos = new List<GameObject>();
    }

    void OnEnable()
    {
        // Garante que não vamos tentar pegar mais controladores do que o máximo disponível
        int quantidadeDeTarefas = Mathf.Min(dia, controladores.Count);

        // Roda o loop até que a quantidade de ativos seja igual à quantidade de tarefas calculada
        while (controladores_Ativos.Count < quantidadeDeTarefas)
            Controlador_Escolhido();
        

        // ativar componentes
        foreach (var item in controladores_Ativos)
        {
            if (item == null) continue; // Pula para o próximo item se for nulo
                

                var RespostasControlador = item.GetComponent<Get_RespostaControlador>();
                item.SetActive(true);

                controladorRegistro.AdicionarControlador(RespostasControlador);
                QuadroTarefas.Preencher_ListaQuadro(RespostasControlador.NomeTarefaNoQuadro);
        }
    }

    private void Controlador_Escolhido()
    {
        int indice = UnityEngine.Random.Range(0, controladores_Dispoviveis.Count);
        controladores_Ativos.Add(controladores_Dispoviveis[indice]);
        controladores_Dispoviveis.RemoveAt(indice); 
    }


    void OnDisable()
    {
        foreach (var item in controladores_Ativos)
        {
            if (item == null) return; 
                item.SetActive(false);
        }
        
        controladores_Ativos.Clear();
        controladores_Dispoviveis = new List<GameObject>(controladores);
      
        QuadroTarefas.Limpar_ListaQuadro();
        controladorRegistro.ResetarControladores();
    }
}