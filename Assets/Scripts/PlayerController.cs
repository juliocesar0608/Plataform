using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

public class PlayerController : MonoBehaviour
{   


    [Header("Movimento")]
    public float speed = 5f;
    private float moveInput;
    public float jumpForce = 12f;


    [Header("Checagem de chão")]
    //Transform vai permitir que capturemos a posição de um objeto na cena
    //No caso, vai estar associado a posição do chão.
    public Transform groundCheck; 
    //Vai cuidar do raio dessa verificação, ou seja, se o groundCheckRadius
    // aumentar, o raio também irá sofrer alterações.
    public float groundCheckRadius = 0.2f;
    //O LayerMask vai ser a variavel que diz: ao procurar o chão,
    // considere apenas os objetos que estejam na layer.
    public LayerMask groundLayer;

    private bool isGrounded; //é a variavel que vai armazenar o valor para detectar se o player
    // está ou não no chão.

    private Rigidbody2D rb; //esta variavel está armazenando a referência do componente Rigidbody 2D
    // O Rigidbody 2D vai servir como componente físico, ou seja, ele cuidar da gravidade, peso,
    //auxiliar os colisores e na velocidade.

    [Header("Vida")] // Cabeçalho para aparecer na Unity.
    public int maxLife = 5; // Vida máxima do player.
    public int currentLife; // Vida atual do player.

    [Header("Dano")]
    public float invicibilityTime = 1f; // Tempo de invencibilidade.
    private bool isInvincible = false; // Está invencível ou não.

    [Header("UI")]
    public TMP_Text lifeText;

    [Header("Ataque")]
    public GameObject projectilePrefab; // Guarda o prefab do projétil.
    public Transform firePoint; // Guarda o ponto de onde o disparo vai sair. 
    private float facingDirection = 1f; // Guarda para que lado o player está olhando/virado.

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //GetComponent: Ele procura no mesmo Gameobject qual o script que está atrelado
        //Estamos procurando o Rigidbody2D e guardando essa referência ao componente na variável rb.
        rb = GetComponent<Rigidbody2D>();

        // A vida atual vai começar com a vida máxima, ou seja,
        // o player vai começar de vida cheia.
        currentLife = maxLife;
        UpdateLifeUI();
        
    }

    // Update is called once per frame
    void Update()
    {
        //Esta linha está verificando se existe algum collider no chão, através do Physics2D.OverlapCircle.
        //O Physics2D é uma classe que vai ficar responsável por operações físicas, consequentemente
        //verifica se existe algum Collider2D no meu objeto (no caso o Player).
        //O OverlapCircle vai fazer essa verificação junto com o Physics para entender se existe algum collider
        // dentro de uma área circular, pegando os parâmetros que eu definir dentro dele, no caso,
        // a posição do chão, o seu raio de verificação e a layer (camada) onde o chão será inserido.
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

    }

    void UpdateLifeUI() {

        // Atualiza o texto da vida na UI se o valor do lifeText
        // for diferente de null (ou seja, nulo).
        if (lifeText != null)
        {
            lifeText.text = "Vida: " + currentLife;
        }
    
    }

    void Die()
    {
        Debug.Log("O Player morreu!");
        // Se o player morrer, o objeto (no caso, o Player) será desativado,
        // ou seja, não estará mais presente na cena.
        gameObject.SetActive(false);
    }

    public void TakeDamage(int damage) {

        // Se o player estiver invencível, não executa desta linha para baixo,
        // a função é interrompida imediatamente, ou seja,
        // ele não receberá dano.
        if (isInvincible) return;

        // Subtraio o valor do dano na vida atual do player
        // a partir do argumento (número) que é passado para a função TakeDamage.
        currentLife -= damage;

        // Atualiza o texto da vida na UI na Unity para exibir depois
        // que estiver com o dano aplicado.
        UpdateLifeUI();

        // Se a minha vida atual for menor ou igual a zero,
        // o método Die() é chamado e o player morre.
        if (currentLife <= 0) {

            // Executa o método que faz o player morrer/desaparecer.
            Die();
        
        }
        else
        {
            StartCoroutine(InvicibilityCoroutine());
        }

    }

    //O FixedUpdate vai ser chamado em intervalos FIXOS de tempo,
    //podendo ser controlado de acordo com o que for necessário.
    //Podemos controlar por exemplo, a movimentação do player sem se preocupar
    //com a quantidade de fps para cada hardware.
    //Ou seja, podemos limitar a quantidade de vezes que ele atualiza os frames no jogo.
    void FixedUpdate()
    {
        //Nesta linha estou fazendo a movimentação de acordo com a física do rigidbody
        //e trazendo os valores definidos nas variaveis para os eixos que vão ser utilizados
        //como nesse caso, o eixo X, para isso, utilizamos o Vector2
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }


    public void OnMove(InputValue value)
    {

        Vector2 input = value.Get<Vector2>();
        moveInput = input.x;

        // Se o valor do moveInput for maior do que 0, o projétil vai para a direita.
        // Se o valor do moveInput for menor do que 0, o projétil vai para a esquerda.
        if (moveInput > 0)
        {

            facingDirection = 1f;

        }

        else if (moveInput < 0) {

            facingDirection = -1f;        
        
        }

    }

    //Aqui, recebemos o comando de pulo do Input System e decidimos
    //a partir dos dados que ele traz se o player o pode pular.
    //O método OnJump é escrito desta maneira porque no Input System a Unity procura
    //métodos com este padrão para poder correlacionar os dados.
    // Esses dados são acessados no nosso código por causa do InputValue, para assim
    //poder verificar se o botão de pulo foi pressionado ou não.
    //Além disso, no meu if estou adicionando uma verificação para saber se o 
    //meu player está em contato com o chão ou não.

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            Jump();

        }

    }

    // Método que recebe o comando de ataque do Input System (Attack) e,
    // se o botão estiver sido pressionado, chama o método Shoot().
    // InputValue value é um tipo de variável que recebe informações
    // da ação do input, como, por exemplo, se o botão foi pressionado ou não.
    public void OnAttack(InputValue value) {

        if (value.isPressed) {

            Shoot();
        
        }
    
    }



    //Este é o metodo que faz o player pular.
    void Jump()
    {
        //aqui nesta linha estou associando ao meu rigidbody o linearVelocity
        //que vai atrelar uma velocidade aos eixos X e Y (no caso de um projeto 2D)
        //Depois eu utilizo do Vector2 para "puxar" esses eixos do meu jogo e
        //passar os parâmetros do que eu quero fazer com eles.
        //Nesse caso, eu estou associando ao eixo Y a força do meu pulo
        //que é o valor da variável jumpForce(12f).
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

    }

    void Shoot() {

        // Se não tiver projétil (que é um Prefab agora) ou (||) não tiver firePoint, para aqui.
        // || é ou, funciona como o &&, mas, neste caso, ou uma condição ou outra sendo
        // verdadeira, o código para de ser executado. Caso contrário, para nesta linha.
        if (projectilePrefab == null || firePoint == null) return;

        // GameObject projectile cria uma variável do tipo GameObject.
        // Instantiate é o método da Unity que cria uma cópia de um objeto.
        // Nesse caso, ele cria uma cópia do prefab do projétil.
        // Ordem dos argumentos: qual objeto vai ser criado, onde o objeto será criado,
        // Quaterion.identity para definir a rotação inicial do objeto, significando que o projétil
        // será criado com a rotação padrão, sem rotação adicional.
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Projectile projectileScript = projectile.GetComponent<Projectile>();

        // Se encontrou o script Projectile roda o que está dentro das chaves.
        if (projectileScript != null) {

            // Chama o método SetDirection() do projétil (disponível no scrip Projectile),
            // e envia para o projétil a direção que ele deve seguir.
            projectileScript.SetDirection(facingDirection);
        
        }

    }

    // Método especial que roda em etapas, "ignorando" o fluxo normal do código na Unity.
    // Coroutine de invencibilidade, ou seja, o player ficará invencível por
    // um tempo determinado pela variável invicibilityTime.
    IEnumerator InvicibilityCoroutine() {

        // Definir o player como invencível.
        isInvincible = true;

        // Esperar o tempo de invencibilidade antes de tornar o player vulnerável novamente.
        // No nosso caso, a variável tem valor de 1f, ou seja, 1 segundo.
        // yield return entrega para a Unity uma instrução de espera ou continuação.
        yield return new WaitForSeconds(invicibilityTime);

        // Torna o player vulnerável novamente.
        isInvincible = false;
    
    }

}
