using UnityEngine;

public class Projectile : MonoBehaviour
{
    // Velocidade do projétil.
    public float speed = 8f;
    // Tempo máximo de vida do projétil antes de ser destruído.
    public float lifeTime = 2f;

    // Para qual objetivo:
    // guardar a direção horizontal do projétil.
    // 1f = vai para direita.
    // -1f = vai para esquerda.
    private float direction = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Neste caso, o Start só vai acontecer quando o projétil
    // for instanciado, ou seja, criado na cena.
    void Start()
    {
        // Destrói o projétil depois de um tempo, para não acumular projéteis na cena.
        // Foi colocado no Start porque o ataque do player só aparece ao pressionar uma tecla,
        // logo, após pressionar uma tecla o projétil dura 2 segundos na tela.
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        // A linha abaixo move o projétil no eixo X ao longo do tempo.
        // A direção é multiplicada para que o projétil possa ir para a direita ou esquerda.
        // Translate é um método do transform, que todo objeto tem,
        // ele desloca/move o objeto em uma direção.
        // Vector2.right é o mesmo que "na direção da direita...".
        // Time.deltaTime faz com que o movimento aconteça por segundo,
        // e não por frame, assim, o projétil anda numa velocidade mais
        // consistente, independente do FPS (Frames Per Second) do jogo.
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }

    // Recebe a direção enviada pelo player.
    public void SetDirection(float dir) {

        direction = dir;
    
    }

    // Detecta a colisão com o inimigo.
    private void OnTriggerEnter2D(Collider2D collision) {

        // Verifica se o objeto atingido é um inimigo, verificando, através da tag "Enemy".
        if (collision.CompareTag("Enemy")) {

            // Destrói o inimigo, em outras palavras, em quem o projétil colidiu.
            Destroy(collision.gameObject);
            // Destrói o projétil depois do impacto.
            Destroy(gameObject);

        }    
    
    }

}
