using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimentoV2 : MonoBehaviour
{
    [Header("Deslocamento no plano")]
    [SerializeField] private float velocidadeDeslocamentoMin = 10f;
    [SerializeField] private float velocidadeDeslocamentoMax = 10f;
    [SerializeField] private float velocidadeRotacao = 10f;
    

    [SerializeField] private GameObject TelaMenu;
    //
    //
    [Header("Pulo")]
    [SerializeField] private float alturaPulo = 1f;
    
    //
    private float velocidadeVertical = 0f;
    private bool pediuPulo = false;
    private Vector3 movimentoFinal;
    private bool Menu;
    //
    private Vector2 inputMovimento;
    private Vector3 movimento;
    private CharacterController character;
    private Transform cameraTransform;
    private float velocidadeDeslocamento;
    
    //
    //
    private float TempoPulo;//armazenar o momento que foi feito o pulo
    private float TempoNoAr;

    //
    //
    //

    private Vector3 ultimaPosicaoValida;

    private void Start()
    {
        ultimaPosicaoValida = transform.position;
    }


    private void Awake()
    {
        character = GetComponent<CharacterController>();

        //Retorna o transform do primeiro gameObj, na hieraquia, que possui o componente Camera
        cameraTransform = FindAnyObjectByType<Camera>().GetComponent<Transform>();
        velocidadeDeslocamento = velocidadeDeslocamentoMin;
        Menu = false;
        TelaMenu.SetActive(Menu);
    }
    
    //
    //
    //
    void Update()
    {
        var deslocamentoPlano = DeslocamentoNoPlanoXZ();
        var deslocamentoVertical = 0f;//DeslocamentoVertical();

        var deslocamentoResultante = new Vector3(deslocamentoPlano.x, deslocamentoVertical, deslocamentoPlano.y);
        
        
        Debug.Log($"Pos: {transform.position} | Deslocamento: {deslocamentoResultante}");

        character.Move(deslocamentoResultante * Time.deltaTime);
    }

    //
    //
    //
    private Vector2 DeslocamentoNoPlanoXZ() 
    {
        

        // Calcula a direção do movimento
        movimento = cameraTransform.forward * inputMovimento.y +
                    cameraTransform.right * inputMovimento.x;

         movimento.y = 0f;
         movimento.Normalize();
         
        
        RotacaoPersonagem();

    
        //multiplicar os vector pela velodidadeDeslocamento
        return new Vector2(movimento.x, movimento.z) * velocidadeDeslocamento;
       
    }

    //
    //
    //
    private float DeslocamentoVertical() 
    {

        //NO CHÃO
        if (character.isGrounded) 
        {
            //Verificar se foi feito o input de pulo
            if (pediuPulo)
            {
                pediuPulo = false;
                velocidadeVertical = Mathf.Sqrt(alturaPulo * -2f * Physics.gravity.y);
                return velocidadeVertical;
            }

            //caso o contrario retornar um valor negativo para garantir que o personagem sempre esteja em contato com alguma superfice 
            return -2f;
        }
        
       
        //NO AR
        TempoNoAr = Time.time - TempoPulo;

        velocidadeVertical += Physics.gravity.y * TempoNoAr;

        return velocidadeVertical;
    }

    //
    //
    //
    private void RotacaoPersonagem() 
    {
        // Rotaciona o personagem
        if (!(movimento.sqrMagnitude > 0.01f)) return;
        
            Quaternion rotacaoAlvo = Quaternion.LookRotation(movimento);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotacaoAlvo,
                velocidadeRotacao * Time.deltaTime
            );
        
    }

    //
    //
    //
    public void OnMove(InputValue value)
    {
        inputMovimento = value.Get<Vector2>();
        inputMovimento.Normalize();
        Debug.Log("tecla pressionada: " + inputMovimento);
    }

    public void OnRun(InputValue value)
    {
        velocidadeDeslocamento = value.isPressed ? velocidadeDeslocamentoMax : velocidadeDeslocamentoMin;
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            TempoPulo = Time.time;//Demarcar o tempo em que foi feito a ação do pulo
            pediuPulo = true;
        }
    }

    public void OnAbrirMenu(InputValue value)
    {

       // Time.timeScale = (!Menu)

        Menu = !Menu;
         TelaMenu.SetActive(Menu);
    }


    private void LateUpdate()
    {
        // Se moveu mais de 5 metros em um único frame
        if (Vector3.Distance(transform.position, ultimaPosicaoValida) > 5f)
        {
            Debug.LogError($"SALTO DETECTADO! De {ultimaPosicaoValida} para {transform.position}");
            Debug.Break(); // Pausa o editor da Unity no frame exato do teleporte!
        }
        ultimaPosicaoValida = transform.position;
    }




}