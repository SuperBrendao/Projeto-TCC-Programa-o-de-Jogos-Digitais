using UnityEngine;
using UnityEngine.InputSystem;

public class movCamera : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float velocidade = 0.15f;
    [SerializeField] private float distancia = 5f;

    private float rotacaoX = 0f;
    private float rotacaoY = 0f;

    private float anguloMin = -85f;
    private float anguloMax = 85f;

    void Start()
    {
        rotacaoX = transform.eulerAngles.y;
        rotacaoY = transform.eulerAngles.x;

        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;
    }

    void LateUpdate()
    {
        if(Time.timeScale==0){
            Cursor.visible = true;
            return;
            }
         Cursor.visible = false;



        if (Mouse.current == null) return;

        Vector2 movimentoMouse = Mouse.current.delta.ReadValue();

        float mouseX = movimentoMouse.x;
        float mouseY = movimentoMouse.y;

        rotacaoX += mouseX * velocidade;
        rotacaoY -= mouseY * velocidade;

        // Limite da rotacao vertical
        rotacaoY = Mathf.Clamp(rotacaoY, anguloMin, anguloMax);

        Quaternion rotacaoDesejada = Quaternion.Euler(rotacaoY, rotacaoX, 0);

        Vector3 direcao = new Vector3(0, 0, -distancia);

        Vector3 posicaoDesejada = player.position + (rotacaoDesejada * direcao);

        transform.position = posicaoDesejada;
        transform.LookAt(player.position);
    }
}