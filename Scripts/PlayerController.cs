using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidadeAndar = 5f;
    public float velocidadeCorrer = 8f;
    public float forcaPulo = 12f;

    [Header("Escalada")]
    public float velocidadeEscalada = 4f;
    private bool estaNaEscada = false;
    private bool estaEscalando = false;

    [Header("Detecção de Chão")]
    public Transform verificadorChao;
    public float raioVerificacao = 0.2f;
    public LayerMask camadaChao;
    private bool estaNoChao;

    private Rigidbody2D rb;
    private Animator anim;
    private float inputHorizontal;
    private float inputVertical;
    private float gravidadeOriginal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        gravidadeOriginal = rb.gravityScale;
    }

    void Update()
    {
        // Captura os inputs do teclado
        inputHorizontal = Input.GetAxisRaw("Horizontal");
        inputVertical = Input.GetAxisRaw("Vertical");

        // Verifica se está tocando o chão
        estaNoChao = Physics2D.OverlapCircle(verificadorChao.position, raioVerificacao, camadaChao);

        // Lógica de Pulo
        if (Input.GetButtonDown("Jump") && estaNoChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        // Ativa o modo escalada se estiver na escada e apertar para cima/baixo
        if (estaNaEscada && Mathf.Abs(inputVertical) > 0f)
        {
            estaEscalando = true;
        }

        // Vira o personagem para a esquerda ou direita
        if (inputHorizontal > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (inputHorizontal < 0) transform.localScale = new Vector3(-1, 1, 1);

        AtualizarAnimacoes();
    }

    void FixedUpdate()
    {
        // Define se está andando ou correndo (tecla Left Shift)
        float velocidadeAtual = Input.GetKey(KeyCode.LeftShift) ? velocidadeCorrer : velocidadeAndar;

        // Aplica movimento horizontal
        rb.linearVelocity = new Vector2(inputHorizontal * velocidadeAtual, rb.linearVelocity.y);

        // Aplica movimento de escalada
        if (estaEscalando)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, inputVertical * velocidadeEscalada);
        }
        else
        {
            rb.gravityScale = gravidadeOriginal;
        }
    }

    void AtualizarAnimacoes()
    {
        if (anim == null) return;

        anim.SetFloat("Velocidade", Mathf.Abs(inputHorizontal));
        anim.SetBool("NoChao", estaNoChao);
        anim.SetBool("Escalando", estaEscalando);
        anim.SetBool("Correndo", Input.GetKey(KeyCode.LeftShift) && Mathf.Abs(inputHorizontal) > 0);
    }

    // Detecta contato com a escada (Trigger)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Escada"))
        {
            estaNaEscada = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Escada"))
        {
            estaNaEscada = false;
            estaEscalando = false;
        }
    }
}
