using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Variável que guarda a referência X, Y e Z da posição
    // do target que vamos seguir (no nosso caso, é o Player).
    public Transform target;
    // A velocidade de suavização do movimento da câmera.
    // Valor maior = câmera que acompanha mais rápido.
    // Valor menor = câmera que acompanha mais suavemente.
    public float smoothSpeed = 5f;
    // A distância entre a câmera e o alvo (Player).
    public Vector3 offset;

    [Header("Eixos que a câmera acompanha")]
    // Define se a câmera vai seguir no Eixo X.
    public bool followX = true;
    // Define se a câmera vai seguir no Eixo Y.
    public bool followY = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // O método LateUpdate é chamado a cada frame, logo após o método Update().
    // No nosso caso, usaremos o LateUpdate para que a câmera só se mova depois que
    // o player se mova (o movimento do player acontece no Update()).
    void LateUpdate()
    {
        // Verifica se o target (Player) está vazio. Se estiver, a função
        // é encerrada para evitar erros de referência nula.
        if (target == null) return;

        // Cria uma variável chamada desiredPosition e
        // armazena nela a posição atual da câmera.
        Vector3 desiredPosition = transform.position;

        // Verifica se a câmera deve seguir no Eixo X.
        // Pega a posição X do target (Player),
        // soma o offset x,
        // e guarda isso como o novo X (posição) desejada para a câmera.
        if (followX) {

            desiredPosition.x = target.position.x + offset.x;
        
        }

        // Verifica se a câmera deve seguir no Eixo Y.
        if (followY) {

            desiredPosition.y = target.position.y + offset.y;
        
        }

        // O Eixo Z é fixo, ou seja, a câmera não vai seguir o alvo no Eixo Z.
        desiredPosition.z = offset.z;

        // transform.position é a posição atual do objeto (Câmera).

        // Vector3.Lerp() faz uma interpolação sua entre a posição atual e a desejada.
        // Em vez de "teletransportar" a câmera direto para a nova posição,
        // o Lerp faz ela ir suavemente.

        // desiredPosition é a posição que a câmera quer alcançar.

        // smoothSpeed * Time.deltaTime controla a suavidade e
        // mantém o movimento consistente ao longo do tempo. 
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

    }

}
