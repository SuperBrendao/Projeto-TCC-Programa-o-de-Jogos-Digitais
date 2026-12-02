using System.Collections.Generic;
using UnityEngine;

public class Get_RespostaControlador : MonoBehaviour
{
    public string Get_RespostaCorreta{get; private set;}   
    public List<string> Get_RespostasPossiveis{get; private set;}
    public string NomeTarefaNoQuadro{get; private set;}
    public string NomeTarefaNoRegistro{get; private set;}


    public void Preencher_RespostasPossiveis(Abs_ControladorTarefas controlador)
    {
        if(controlador == null) return;

        Get_RespostasPossiveis = controlador.Get_ListRespostas();
        Get_RespostaCorreta = controlador.Get_RespostaCorreta();
        NomeTarefaNoQuadro = controlador.Get_TarefaNoQuadro();
        NomeTarefaNoRegistro = controlador.Get_TarefaNoRegistro();
       
        Debugar();
    }  




    private void Debugar()
    {
        string MostrarRespostasPossiveis = "";
        

    foreach (var item in Get_RespostasPossiveis)
            MostrarRespostasPossiveis += item + " ";


            Debug.Log
                (
                  
                  "Quadro :" + NomeTarefaNoQuadro +
                  "\n Registro : " + NomeTarefaNoRegistro+
                  "\n Respostas :" + MostrarRespostasPossiveis +
                  "\n Resposta Correta :" +  Get_RespostaCorreta
                );        
    }
}
