using UnityEngine;

public class OpenMenu : MonoBehaviour
{
    //Bloque de variables
    public bool estaAbierto = false;
    // = significa asignación
    public GameObject panelOptions;

    public void MenuOptions()
    {
        //significa comprobación
        if(estaAbierto == true)
        {
            // Aqui solo entra si se cumple la condición del if

            //cambio el valor el bool
            estaAbierto = false;
            //desactivo el gameObject del panel que he pasado por referencia arrastrando en Unity
            panelOptions.SetActive(false);
            //lanzo un mensaje a la consola
            Debug.Log("El menu está cerrado");

        }

        else //si la condición del if no se cumple entra aqui
        {
            //cambio el valor el bool
            estaAbierto = true;
            //desactivo el gameObject del panel que he pasado por referencia arrastrando en Unity
            panelOptions.SetActive(true);
            //lanzo un mensaje a la consola
            Debug.Log("El menu está cerrado");
        }

    }
}
