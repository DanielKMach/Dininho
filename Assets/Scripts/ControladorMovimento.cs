using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ControladorMovimento : MonoBehaviour
{
    [SerializeField] float _forcaPulo = 1;
    [SerializeField] InputActionReference _inputPulo;

    Rigidbody2D _rigidbody;
    bool _pular = false;

    void FixedUpdate()
    {
        if (_pular)
        {
            _rigidbody.linearVelocityY = _forcaPulo;
            _pular = false;
        }
    }

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        _inputPulo.action.performed += QuandoPular;
    }

    void OnDisable()
    {
        _inputPulo.action.performed -= QuandoPular;
    }

    void QuandoPular(InputAction.CallbackContext contexto)
    {
        if (contexto.ReadValue<float>() > .5f)
        {
            _pular = true;
        }
    }
}
