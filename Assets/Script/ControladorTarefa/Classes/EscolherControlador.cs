using UnityEngine;

public static class EscolherControlador
{

    public enum TipoControlador
    {
        None,
        LigaDesliga
    }

    public static Abs_ControladorTarefas Escolher(TipoControlador nome, System.Collections.Generic.List<GameObject> objects) 
    {
        switch (nome)
        {
            case TipoControlador.LigaDesliga:
                return new ControladorLigaDesliga(objects);
            default:
                return null;
        }
    }
}
