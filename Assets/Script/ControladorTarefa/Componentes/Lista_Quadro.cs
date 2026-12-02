
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Lista_Quadro : MonoBehaviour
{
    [SerializeField] private TMP_Text TextoQuadro;
    
    public List<string> ListaQuadro { get; private set; }

    public void Preencher_ListaQuadro(string elemento)
    {
        if(ListaQuadro == null) ListaQuadro = new List<string>();
            ListaQuadro.Add(elemento);

        Atualizar_TextoQuadro();
    }
    

    public void Limpar_ListaQuadro()
    {
        if(ListaQuadro == null) return;
            ListaQuadro.Clear();

        Atualizar_TextoQuadro();
    }



    private void Atualizar_TextoQuadro()
    {
        if (TextoQuadro == null) return;

        TextoQuadro.text = string.Join("\n", ListaQuadro);
    }
}
