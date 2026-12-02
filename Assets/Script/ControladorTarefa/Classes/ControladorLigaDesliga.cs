using System.Collections.Generic;
using UnityEngine;

    public class ControladorLigaDesliga : Abs_ControladorTarefas
    {
        public ControladorLigaDesliga(List<GameObject> Objetos) : base(Objetos)
        {
            this.NomeTarefasNoQuadro = new List<string>() { "Numero de maquinas disponiveis", "Numero de maquinas não disponiveis" };
            this.NomeTarefasNoRegistro = new List<string>() { "A quandidade de maquinas que estão no local e de :", "A quandidade de maquinas, que nao estao no local e de :"};
        }

        public override void IniciarControlador()
        {
            Randomizar_NomeTarefaRegistro();

            switch (Get_TarefaNoQuadro()) 
            {
                case "Numero de maquinas disponiveis":
                    CategoriaDeMaquina();

                    return;
                case "Numero de maquinas não disponiveis":

                    foreach (var item in Objetos)
                        item.SetActive(false);

                CategoriaDeMaquina();
                    return;
            }
        }

    //
    //
    // 

        private void CategoriaDeMaquina()
    {   
            Randimizar_ElementosAfetados(new List<GameObject>(Objetos));
            Set_RespostasPossiveis();    
    }

    //
    //
    //

   
 public override void Reset() 
        {
            foreach (var item in Objetos)
              if(item!=null)  item.SetActive(true);
        }
    
    //
    //
    //

    protected override void Set_RespostasPossiveis()
    {
       var Respostas = new List<string>();

        foreach (var item in Objetos){
            Respostas.Add(System.Convert.ToString(Objetos.IndexOf(item)));
        }

        Respostas.Add(System.Convert.ToString((Objetos.Count)));

        this.Respostas = Respostas;
    }

    //
    //
    //

    protected override void Randimizar_ElementosAfetados(List<GameObject> lista)
    {

       bool EstadoDeAtividadeObj = lista[0].activeSelf;

        int ElementosAfetados = Random.Range(0, Objetos.Count);
        
        RespostaCorreta = System.Convert.ToString(Objetos.Count - ElementosAfetados);

        if (ElementosAfetados > 0)
            {
                while (ElementosAfetados > 0)
                {
                    int indice = Random.Range(0, lista.Count);
                    lista[indice].SetActive(!EstadoDeAtividadeObj);
                    lista.RemoveAt(indice);

                    ElementosAfetados--;
                }
            }
    }

    //
    //
    //

    
}