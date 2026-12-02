using System.Collections.Generic;

using UnityEngine;

[RequireComponent(typeof(Get_RespostaControlador))]

public class Controlador : MonoBehaviour
{
    [SerializeField]
    private EscolherControlador.TipoControlador tipo = EscolherControlador.TipoControlador.None;

    [SerializeField] private List<GameObject> Objetos;
    
    private Abs_ControladorTarefas _Controlador;
    private Get_RespostaControlador Get_RespostaControlador;
    
    private void Awake(){
        Get_RespostaControlador = GetComponent<Get_RespostaControlador>();
        gameObject.SetActive(false);
    }

    private void OnDisable()
    { 
        if (_Controlador == null)return;
        
        _Controlador.Reset();
       // _Controlador = null;
    }


    private void OnEnable() {
        if (tipo == EscolherControlador.TipoControlador.None) MessagemErrorEnumNone();

        _Controlador = EscolherControlador.Escolher(tipo, Objetos);
        _Controlador.IniciarControlador();
        Get_RespostaControlador.Preencher_RespostasPossiveis(_Controlador);
    }


    private void MessagemErrorEnumNone() 
    {
        Debug.LogError($"N�o foi atribuido um  'Tipo' de controlador no GameObject {gameObject.name}");

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
      
    }
}