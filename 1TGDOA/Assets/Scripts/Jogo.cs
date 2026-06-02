using UnityEngine;

public class Jogo : MonoBehaviour
{
    int vidaPikachu = 100;
    int acaoPikachu;
    int forcaPikachu;

    int vidaCharmander = 100;    
    int acaoCharmander;
    int forcaCharmander;

    bool jogando = true;

    void Update()
    {
        if (Input.anyKeyDown && jogando == true)
        {
            // PERSNAGEM ESCOLHE ACAO 0 DEFESA - 1 ATAQUE
            acaoCharmander = Random.Range(0, 3);
            acaoPikachu = Random.Range(0, 3);

            if (acaoCharmander == 1 || acaoPikachu == 1)
            {
                print("Defesa, rodada anulada.");
            }
            else
            {
                // DEFINE ATAQUE DO PIKACHU
                forcaPikachu = Random.Range(1, 10);
                // DEFINE ATAQUE DO CHARMANDER
                forcaPikachu = Random.Range(1, 10);
                               

                // DEFINE O RESULTADO DO ATAQUE
                if(forcaPikachu == forcaCharmander)
                {
                    print("Ataque anulado, forças iguais.");
                }
                else
                {
                    // REMOVE PONTOS DE VIDA EM QUEM TEM MENOR FORÇA DE ATAQUE
                    if(forcaPikachu > forcaCharmander)
                    {
                        vidaCharmander = vidaCharmander - forcaPikachu;
                    }
                    else
                    {
                        vidaPikachu = vidaPikachu - forcaCharmander;
                    }

                    // EXECUTA SE ALGUEM PERDEU
                    if(vidaPikachu <= 0 || vidaCharmander <= 0)
                    {
                        jogando = false;

                        // DEFINE QUEM VENCEU
                        if(vidaCharmander > 0)
                        {
                            print("Pikachu, venceu.");
                        }
                        else
                        {
                            print("Charmander, venceu.");
                        }
                    }
                }
            }
            print("Pikachu: " + vidaPikachu);
            print("Charmander: " + vidaCharmander);
            print("------------------------------");
        }        
    }
}
