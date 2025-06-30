using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Inimigo : MonoBehaviour
{
    [SerializeField] float _velocidade = 1f;
    [SerializeField] float _altura = 0f;
    [SerializeField] int _damage = 50;
    [SerializeField] float _tempoDesaparecer = 5f;

    Rigidbody2D _rigidbody;

    public int Dano => _damage;

    public float Velocidade
    {
        get => _velocidade;
        set => _velocidade = value;
    }

    public float Altura => _altura;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        _rigidbody.MovePosition(
            new Vector2(
                _rigidbody.position.x - _velocidade * Time.fixedDeltaTime,
                _altura
            )
        );
        _tempoDesaparecer -= Time.fixedDeltaTime;
        if (_tempoDesaparecer <= 0f)
        {
            Destroy(gameObject);
        }
    }
}