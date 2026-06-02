using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private string nome;           // GUARDAR LETRAS, SIMBOLOS E NÚMEROS NÃO QUANTIFICAVEIS
    [SerializeField] private int idade;             // INT PARA NÚMEROS INTEIROS
    [SerializeField] private float altrua;          // FLOAT PARA NÚMEROS DECIMAIS
    [SerializeField] private bool estudante;        // BOOL GUARDAR VALORES LÓGICOS (TRUE/FALSE)

    private void Start()
    {
        print(nome);
        print(idade);
        print(altrua);
        print(estudante);
    }

}
