using UnityEngine;

public class Parallax : MonoBehaviour
{

    public Transform cameraTransform;

    [Header("Configuração Parallax")]
    [Range(0f,1f)] //O Range cria um slider (régua) de 0 a 1 no Inspector da Unity
    public float parallaxEffect = 0.5f;

    private Transform[] layers;
    //O Array interno vai armazenar os backgrounds, fazendo com que cada 
    //posição do array, guarde 1 transform dos filhos desse objeto
    //no caso, o objeto vai ser os background far,middle e near, 
    //que estarão associados a esse script
    //Exemplo:
    // layers [0] -> Transform do background01
    // layers [1] -> Transform do background02
    // layers [2] -> Transform do background03

    private float spriteWidth;
    private float lastPositionCameraX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int count = transform.childCount;
        //Podemos encarar esta variavel como se fosse uma pergunta:
        //Quantos filhos existem no transform?
        //Aqui pegamos a QUANTIDADE de filhos associados a esse objeto
        //que será anexado, ou seja, vai ver quantos backgrounds existem
        //através da propriedade childCount

        layers = new Transform[count];
        //Cria um Array do tipo Transform que tem o tamanho definido pela
        //variável count. Ou seja, estamos reservando espaços para guardar
        //exatamente a quantidade de filhos do meu objeto

        //PARA (início; condição; incremento)
        //início: vou ditar qual vai ser o valor que realizará o início do loop
        //condição: é o que precisa ser feito para o loop acontecer
        //incremento: vai adicionar um valor ao índice para que o loop continue progredindo
        //-----------------------
        //No contexto do nosso jogo, o for está fazendo o seguinte:
        //int i = 0 -> significa que ele vai começar pelo primeiro elemento (posição 0 do array)
        //i < count -> enquanto ainda existirem os filhos do meu objeto, 
        //ele vai continuar realizando o loop
        //i++ -> a cada volta do loop, vai para o próximo índice
        //então, se ele começa em 0, o próximo vai seguir a ordem igual os arrays (0,1,2,3,4...)
        for (int i = 0; i < count; i++)
        {
            layers[i] = transform.GetChild(i);
            //Armazena cada filho dentro do array e linka com a quantidade de loops (i)
        }

        SpriteRenderer sr = layers[0].GetComponent<SpriteRenderer>();
        // Pega o SpriteRenderer do primeiro layer
        spriteWidth = sr.bounds.size.x;
        //o bounds é uma propriedade da Unity que cria 
        //uma "caixa invisível" que envolve o meu objeto
        //Com isso, podemos pegar os valores desse objeto e manipular de formas diferentes
        //Como por exemplo:
        //bounds.size -> significa que eu quero o tamanho total dessa caixa (objeto)
        //bounds.center -> significa que eu quero os valores do centro
        //bounds.extents -> eu quero metade do tamanho desse objeto

        if (cameraTransform != null)
        {
            lastPositionCameraX = cameraTransform.position.x;
            //Guarda a posição inicial da câmera no eixo X
            
        }

    }
    //O LateUpdate executa depois do Update
    void LateUpdate()
    {
        if (cameraTransform == null) return;
        
        float deltaX = cameraTransform.position.x - lastPositionCameraX;

        //PARA CADA Transform layer que estiver no meu array layers
        //Execute o que estiver dentro das chaves
        foreach (Transform layer in layers)
        {
            layer.position += new Vector3(deltaX * parallaxEffect, 0f, 0f);
            //deltaX = vai dizer o quanto minha câmera se movimentou
            //parallaxEffect = define o quanto o fundo se move 
            //para fazer o efeito de profundidade
            //Ou seja, nessa linha estou dizendo que a camada vai se mover no eixo X
            //adicionando o valor do quanto a câmera andou 
            //e multiplicando pelo parallaxEffect
        }

        lastPositionCameraX = cameraTransform.position.x;
        //Aqui estamos passando o lastPositionCameraX para que ele atualize a posição
        //anterior da câmera para que vá para o próximo frame

        foreach (Transform layer in layers)
        {
            Transform rightNear = GetRightNearLayer();
            //Pegar o layer (background) que está mais à direita

            Transform leftNear = GetLeftNearLayer();
            //Pegar o layer (background) que está mais à esquerda

            float cameraX = cameraTransform.position.x;

            //SE a posição da câmera menos a posição do layer for maior
            //que a largura do sprite, significa que esse background está ficando
            //para trás, ou seja está indo para fora da tela
            if (cameraX - layer.position.x >= spriteWidth)
            {
                layer.position = new Vector3(rightNear.position.x + spriteWidth,
                    layer.position.y, layer.position.z);
                //Reposicionando o layer para a direita criando a ilusão de
                //cenário infinito, sem necessáriamente destruir, apenas trocando
                //de lugar
            }

            if(layer.position.x - cameraX >= spriteWidth)
            {
                layer.position = new Vector3(leftNear.position.x - spriteWidth,
                    layer.position.y, layer.position.z);

            }


        }

    }
    //Função que retorna o layer que estiver mais à direita
    Transform GetRightNearLayer()
    {
        Transform rightNear = layers[0]; //Assume que o primeiro objeto
                                         //é o que está mais à direita
            
        //PARA CADA transform que ele achar
        //Executa o que está dentro das chaves
        foreach (Transform layer in layers)
        { 
            //SE encontrar um layer mais à direita que o layer atual que
            // está sendo exibido, execute o que estiver dentro das chaves
            if (layer.position.x > rightNear.position.x) {
                
                //atualizando a referência, o rightNear vai receber 
                // a posição que estiver no layer
                rightNear = layer;
            }
        }

        return rightNear; //Retorna o layer que foi encontrado
    }

    Transform GetLeftNearLayer()
    {

        Transform leftNear = layers[0];

        foreach (Transform layer in layers)
        {
            if (layer.position.x < leftNear.position.x)
            {
                leftNear = layer;
            }
        }

        return leftNear;
    }

}
