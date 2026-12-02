using System.Collections.Generic;
using UnityEngine;

public abstract class Abs_ControladorTarefas 
{
    protected List<GameObject> Objetos;
    protected List<string> NomeTarefasNoQuadro;
    protected List<string> NomeTarefasNoRegistro;
    protected List<string> Respostas;

    protected string RespostaCorreta;
    protected string NomeTarefaNoRegistro_Sortiada;
    protected string NomeTarefaNoQuadro_Sortiada;

    protected Abs_ControladorTarefas(List<GameObject> Objetos)
    {
       
        this.Objetos = Objetos ?? new List<GameObject>(); 
        
        this.NomeTarefasNoQuadro = new List<string>();
        this.NomeTarefasNoRegistro = new List<string>();
        this.Respostas = new List<string>();
    }

    public abstract void IniciarControlador();
    protected abstract void Set_RespostasPossiveis();
    protected abstract void Randimizar_ElementosAfetados(List<GameObject> Objetos);


    public abstract void Reset();

    protected void Randomizar_NomeTarefaRegistro() 
    {
        int valor = UnityEngine.Random.Range(0, NomeTarefasNoQuadro.Count);
        NomeTarefaNoQuadro_Sortiada = NomeTarefasNoQuadro[valor];
        NomeTarefaNoRegistro_Sortiada = NomeTarefasNoRegistro[valor];
    }

    public string Get_TarefaNoQuadro() =>
        NomeTarefaNoQuadro_Sortiada;
    
    public string Get_TarefaNoRegistro() =>
        NomeTarefaNoRegistro_Sortiada;


    public string Get_RespostaCorreta() =>
        RespostaCorreta;

    public List<string> Get_ListRespostas() =>
       Respostas;   
}
