using UnityEngine;

public class ControladorStart : MonoBehaviour
{
    [SerializeField] private GameObject MenuStart;
    [SerializeField] private GameObject MenuPreenchimento;



    private GameObject[] MenuPostenchimento;
    private bool FezStart=false;
    private bool MostrarPreenchimento = false;

    private int indice=0;

    private void Awake()
    {
        MenuPostenchimento = new GameObject[] { MenuStart, MenuPreenchimento};

        MenuStart.SetActive(false);
        MenuPreenchimento.SetActive(false);

    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        MenuPreenchimento.SetActive(true);
    }


    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;


        MenuPreenchimento.SetActive(false);

    }

    public void Start() 
    {
        MenuStart.SetActive(false);
        FezStart=true;
    }
}
