using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Status do Jogador")]
    public int vidas = 3;
    public int pontos = 0;

    [Header("Interface (HUD)")]
    public Text textoPontos;
    public Text textoVidas;

    [Header("Áudio (SFX)")]
    public AudioSource audioSource;
    public AudioClip somColeta;
    public AudioClip somDano;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        AtualizarHUD();
    }

    public void AdicionarPontos(int valor)
    {
        pontos += valor;
        if (audioSource && somColeta) audioSource.PlayOneShot(somColeta);
        AtualizarHUD();
    }

    public void ReceberDano(int dano)
    {
        vidas -= dano;
        if (audioSource && somDano) audioSource.PlayOneShot(somDano);
        AtualizarHUD();

        if (vidas <= 0)
        {
            // Reinicia a fase atual ao perder todas as vidas
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void AtualizarHUD()
    {
        if (textoPontos != null) textoPontos.text = "Pontos: " + pontos;
        if (textoVidas != null) textoVidas.text = "Vidas: " + vidas;
    }

    public void ProximaFase(string nomeProximaCena)
    {
        SceneManager.LoadScene(nomeProximaCena);
    }
}

