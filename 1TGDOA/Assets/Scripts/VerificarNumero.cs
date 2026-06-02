using UnityEngine;

public class VerificarNumero : MonoBehaviour
{
    [SerializeField] private int numero;

    void Start()
    {
        // VERIFICA SE O NÚMERO E POSITIVO, NEGATIVO OU ZERO
        if(numero == 0)
        {            
            print("Número é igual a zero.");
        }
        else
        {         
            if(numero > 0)
            {
                print("Número é positivo.");
            }
            else
            {
                print("Número é negativo.");
            }
        }

        // VERIFICAR SE NÚMERO É PAR OU IMPAR
        if(numero % 2 == 0)
        {
            print("Número é par.");
        }
        else
        {
            print("Número é impar.");
        }

    }
}
