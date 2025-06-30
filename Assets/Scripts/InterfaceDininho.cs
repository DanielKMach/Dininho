using TMPro;
using UnityEngine;

public class InterfaceDininho : MonoBehaviour
{
    [SerializeField] GerenciadorVida _gerenciadorVida;
    [SerializeField] GerenciadorPontuacao _gerenciadorPontuacao;

    [Header("Elementos da Interface")]
    [SerializeField] TMP_Text _textoVida;
    [SerializeField] TMP_Text _textoPontuacao;

    Color _corInicial;

    void Start()
    {
        _corInicial = _textoVida.color;
    }

    void Update()
    {
        _textoVida.text = $"{_gerenciadorVida.Vida} / {_gerenciadorVida.VidaMaxima}";
        _textoVida.color = (_gerenciadorVida.Vida <= 30) ? Color.red : _corInicial;
        _textoPontuacao.text = _gerenciadorPontuacao.Pontuacao.ToString("D6");
    }
}
