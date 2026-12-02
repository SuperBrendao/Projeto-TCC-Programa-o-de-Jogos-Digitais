using UnityEngine;

[RequireComponent(typeof(Interacao))]

public class AnomaliaLuzPiscando : MonoBehaviour
{
    [SerializeField]
    private float Amplitude = 2f;

    [SerializeField]
    private GameObject objEmisor;

    [SerializeField]
    [Range(0.1f, 100f)]
    private float Velocidade=5f;

   
    private Interacao interacao;
    private Material materialRenderEmisor;
    private Color cor;
    private Light luz;

    private void Awake()
    { 

        interacao = GetComponent<Interacao>();
       

        interacao.enabled =false;
       
        ConfiguracaoRender();
        ConfiguracaoLight();   
    }


    // Update is called once per frame
    void Update()
    {
        float intensidade = Mathf.PingPong(Time.time * Velocidade, Amplitude);
        
        luz.intensity = intensidade*10;
        SelecionarCorRender(intensidade);

        if (!interacao.enabled) return;

        if (!interacao.ValidarInteracao()) return;

        this.enabled = false;   
    }


    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        interacao.enabled = true;
    }


    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        interacao.enabled = false;
    }

    private void OnDisable()
    {
        luz.enabled =false;
gameObject.SetActive (false);

       SelecionarCorRender(0);
    }


    private void SelecionarCorRender(float valor) =>
        materialRenderEmisor.SetColor("_EmissionColor", cor*valor);
    

    private void ConfiguracaoRender()
    {
        materialRenderEmisor = objEmisor.GetComponent<Renderer>().material;
        materialRenderEmisor.EnableKeyword("_EMISSION");
        cor = materialRenderEmisor.color;
    }
    
    
    private void ConfiguracaoLight()
    {
         luz=objEmisor.AddComponent<Light>();
       // luz = objEmisor.GetComponent<Light>();
        luz.color = cor;
    }
}
