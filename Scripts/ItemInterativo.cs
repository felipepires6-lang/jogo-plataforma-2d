using UnityEngine;

public class ItemInterativo : MonoBehaviour
{
    public enum TipoObjeto { Coletavel, Dano, FimDeFase }
    public TipoObjeto tipo;

    public int valor = 1;
    public string nomeProximaFase;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            switch (tipo)
            {
                case TipoObjeto.Coletavel:
                    GameManager.instance.AdicionarPontos(valor);
                    Destroy(gameObject);
                    break;

                case TipoObjeto.Dano:
                    GameManager.instance.ReceberDano(valor);
                    break;

                case TipoObjeto.FimDeFase:
                    GameManager.instance.ProximaFase(nomeProximaFase);
                    break;
            }
        }
    }
}
