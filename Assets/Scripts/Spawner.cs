using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] Inimigo[] _inimigos;

    [Header("Configurações de Spawn")]
    [SerializeField] Metrica _intervalo;
    [SerializeField] Metrica _velocidade;

    float _tempoDecorrido = 0f;
    float _tempoAteSpawn = 0f;

    static readonly int _shaderScroll = Shader.PropertyToID("_GlobalScrollSpeed");

    void Update()
    {
        _tempoDecorrido += Time.deltaTime;
        _tempoAteSpawn -= Time.deltaTime;
        if (_tempoAteSpawn <= 0f)
        {
            _tempoAteSpawn = _intervalo.ValorAtual(_tempoDecorrido);
            SpawnInimigo();
        }
        Shader.SetGlobalFloat(_shaderScroll, _velocidade.ValorAtualConstante(_tempoDecorrido));
    }

    void SpawnInimigo()
    {
        int indiceAleatorio = Random.Range(0, _inimigos.Length);
        Inimigo inimigoSelecionado = _inimigos[indiceAleatorio];
        Inimigo inimigo = Instantiate(inimigoSelecionado, transform.position, Quaternion.identity);
        inimigo.Velocidade = _velocidade.ValorAtual(_tempoDecorrido);
    }

    public void Reiniciar()
    {
        _tempoDecorrido = 0f;
        _tempoAteSpawn = 0f;
    }

    [System.Serializable]
    public class Metrica
    {
        [SerializeField] Vector2 _limites;
        [SerializeField] Vector2 _valorInicial;
        [SerializeField] float _incrementoAdicional;
        [SerializeField] float _incrementoMultiplicativo;

        public float ValorInicialMinimo => _valorInicial.x;
        public float ValorInicialMaximo => _valorInicial.y;
        public float LimiteMinimo => _limites.x;
        public float LimiteMaximo => _limites.y;
        public float IncrementoAdicional => _incrementoAdicional;
        public float IncrementoMultiplicativo => _incrementoMultiplicativo;

        public float ValorAtual(float tempoDecorrido)
        {
            float valor = Random.Range(_valorInicial.x, _valorInicial.y);
            valor += valor * _incrementoMultiplicativo * tempoDecorrido;
            valor += _incrementoAdicional * tempoDecorrido;
            valor = Mathf.Clamp(valor, _limites.x, _limites.y);
            return valor;
        }
        public float ValorAtualConstante(float tempoDecorrido)
        {
            float valor = (_valorInicial.x + _valorInicial.y) / 2f;
            valor += valor * _incrementoMultiplicativo * tempoDecorrido;
            valor += _incrementoAdicional * tempoDecorrido;
            valor = Mathf.Clamp(valor, _limites.x, _limites.y);
            return valor;
        }
    }
}