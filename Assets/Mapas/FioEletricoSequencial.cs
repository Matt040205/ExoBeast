using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class FioEletricoPorPonto : MonoBehaviour
{
    [Header("Pontos de fixação")]
    public Transform pontoDeInicio;
    public Transform pontoDeFim;

    [Header("Cabo")]
    [Range(2, 30)] public int resolucao = 8;
    public float caimento = 0.6f;
    public float larguraDoFio = 0.03f;

    private LineRenderer linha;
    private Vector3[] pontos;
    private Vector3 inicioAnterior, fimAnterior;
    private float quedaAnterior, larguraAnterior;
    private bool pronto;

    private void OnEnable()
    {
        linha = GetComponent<LineRenderer>();
        pronto = false;
        Atualizar();
    }

    private void OnValidate() => pronto = false;

    private void LateUpdate() => Atualizar();

    private void Atualizar()
    {
        if (!linha) return;
        if (!pontoDeInicio || !pontoDeFim)
        {
            if (linha.positionCount != 0) linha.positionCount = 0;
            pronto = false;
            return;
        }

        Vector3 inicio = pontoDeInicio.position;
        Vector3 fim = pontoDeFim.position;
        int quantidade = Mathf.Clamp(resolucao, 2, 30);
        if (pronto && inicio == inicioAnterior && fim == fimAnterior &&
            quantidade == pontos.Length && quedaAnterior == caimento && larguraAnterior == larguraDoFio)
            return;

        if (pontos == null || pontos.Length != quantidade)
            pontos = new Vector3[quantidade];

        for (int i = 0; i < quantidade; i++)
        {
            float t = (float)i / (quantidade - 1);
            pontos[i] = Vector3.Lerp(inicio, fim, t) - Vector3.up * (4 * caimento * t * (1 - t));
        }

        // A largura em unidades de mundo fica estável ao alternar entre as duas câmeras.
        linha.useWorldSpace = true;
        linha.widthMultiplier = 1f;
        linha.startWidth = linha.endWidth = larguraDoFio;
        linha.positionCount = quantidade;
        linha.SetPositions(pontos);

        inicioAnterior = inicio;
        fimAnterior = fim;
        quedaAnterior = caimento;
        larguraAnterior = larguraDoFio;
        pronto = true;
    }
}
