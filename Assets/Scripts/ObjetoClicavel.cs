using UnityEngine;
using System;

public class ObjetoClicavel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public event Action onClicked;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown()
    {
        Debug.Log("Objeto clicado!");
        onClicked?.Invoke();
    }
}
