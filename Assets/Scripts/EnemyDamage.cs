using UnityEngine;

public class EnemyDamage : MonoBehaviour
{

    // Variável para definir o dano que o inimigo causará ao colidir com ele.
    public int damage = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Método chamado quando ocorre uma colisão com outro objeto 2D.
    // É um método especial da Unity chamado automaticamente
    // quando acontece uma colisão física 2D entre objetos.
    // Ele guarda as informações sobre a colisão que aconteceu, como, por exemplo,
    // com qual objeto colidiu.
    private void OnCollisionEnter2D(Collision2D collision)
    {

        // Procura no objeto que colidiu o script do player, o PlayerController,
        // Aqui, estamos pegando o GameObject que colidiu,
        // e procuramos no GameObject que colidiu um componente/script do tipo:
        // PlayerController, que é o script do player.
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();

        // Verifica se realmente quem bateu foi o player, ou seja,
        // se o componente/script PlayerController existe no objeto que colidiu.
        if (player != null) { 
        
        // Chama o método que criamos no PlayerController para aplicar o dano ao jogador.
        player.TakeDamage(damage);

        }

    }

}
