using UnityEngine;

public class Dados : MonoBehaviour
{

    int dadoJogador1;
    int dadoJogador2;

    private void Start()
    {
        dadoJogador1 = Random.Range(1, 7);
        dadoJogador2 = Random.Range(1, 7);

        print("Jogador 1, tirou " + dadoJogador1 + " em seu dado.");
        print("Jogador 2, tirou " + dadoJogador2 + " em seu dado.");

        if (dadoJogador1 == dadoJogador2)
        {
            print("Empataram.");
        }
        else if (dadoJogador1 > dadoJogador2)
        {
            print("Jogador 1, venceu.");
        }
        else
        {
            print("Jogador 2, venceu.");
        }
    }



}
