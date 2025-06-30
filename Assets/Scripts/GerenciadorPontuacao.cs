using UnityEngine;

public class GerenciadorPontuacao : MonoBehaviour
{
    [SerializeField] int _pontosPorSegundo = 10;

    float _inicio = 0f;

    public int Pontuacao => Mathf.FloorToInt((Time.time - _inicio) * _pontosPorSegundo);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reiniciar();
    }

    public void Reiniciar()
    {
        _inicio = Time.time;
    }
}
