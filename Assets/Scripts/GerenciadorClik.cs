using UnityEngine;

public class GerenciadorClik : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private ObjetoClicavel objetoClicavel;
    private int pontuacao = 0;

    void Start()
    {
      objetoClicavel.onClicked += aumentaPontuacao;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void aumentaPontuacao() 
    { 
        pontuacao++;
        Debug.Log("Pontuação: " + pontuacao);
    }
    
}
