using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine miCorrutina;


    private IEnumerator CorrutinaRotarAutomatico()
    {
        CambiarARojo();
        yield return new WaitForSeconds(2.5F);
        CambiarAAmarillo();
        yield return new WaitForSeconds(2.5F);
        CambiarAVerde();
        yield return new WaitForSeconds(2.5F);
        flag = false;
        RotarAutomatico();
    }
    public void RotarAutomatico()
    {
        if(flag == false)
        {
            flag = true;
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
        
    }
    public void DetenerModoAuto()
    {
        if (flag == true)
        {
            StopCoroutine(miCorrutina);
            flag = false;
        }
    }
    public void DetenerUnaCorrutina()
    {
       if (flag == true)
        { 
            //Con esto paramos una corrutina en especifico en vez de parar todas
            StopCoroutine(miCorrutina);
            //Vacio variable de la corrutina, es solo buena practica
            miCorrutina = null;
            flag = false;

        }

       
    }
    
    
    public void CambiarARojo()
    {
        //Enciendo el indice 0 del array de bloques, que es el rojo
        bloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarAAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }
    public void CambiarAVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}
