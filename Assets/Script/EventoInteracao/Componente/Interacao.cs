using UnityEngine;
using TMPro;

public class Interacao: MonoBehaviour
{
    [SerializeField] TextMeshProUGUI canvas;


 


    public bool ValidarInteracao() =>
         Input.GetKeyDown(KeyCode.E);

    void Awake()
    {
        canvas.enabled = false;
    }

    private void OnEnable()
    {
       
            canvas.enabled = true;
         

    }

    private void OnDisable()
    {
        canvas.enabled = false;
    }
}
