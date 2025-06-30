using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class GerenciadorVida : MonoBehaviour
{
    [SerializeField] int _vidaMaxima = 100;
    [SerializeField] InputActionReference _inputReiniciar;
    [SerializeField] Spawner _spawner;

    bool _vivo = true;
    int _vida = 100;
    Vector3 _posicaoInicial;

    public int Vida => _vida;
    public int VidaMaxima => _vidaMaxima;
    public bool Vivo => _vivo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Reiniciar();
        _posicaoInicial = transform.position;
    }

    void OnEnable()
    {
        _inputReiniciar.action.performed += QuandoReiniciar;
    }

    void OnDisable()
    {
        _inputReiniciar.action.performed -= QuandoReiniciar;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Inimigo inimigo))
        {
            _vida -= inimigo.Dano;
            if (_vida < 0) _vida = 0;
            if (_vida <= 0) Perder();
        }
    }

    void QuandoReiniciar(InputAction.CallbackContext context)
    {
        if (context.ReadValue<float>() > .5f)
        {
            Reiniciar();
        }
    }

    public void Reiniciar()
    {
        if (_vivo) return;
        _vida = _vidaMaxima;
        _vivo = true;
        _posicaoInicial = transform.position;
        _spawner.Reiniciar();
        foreach (var inimigo in FindObjectsByType<Inimigo>(FindObjectsSortMode.None))
        {
            Destroy(inimigo.gameObject);
        }
        Time.timeScale = 1f;
    }

    public void Perder()
    {
        if (!_vivo) return;
        _vivo = false;
        Time.timeScale = 0f;
    }
}
