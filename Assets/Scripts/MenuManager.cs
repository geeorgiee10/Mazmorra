using UnityEngine;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TMP_InputField PosInitInput;
    public TMP_InputField NBombsInput;

    public TextMeshProUGUI error;

    public GameObject panel;

    public static MenuManager instance;

    public int numRoomsInt;
    public int PosInitInt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        instance = this;
    }

    public void CrearMazmorras()
    {
        numRoomsInt = int.Parse(NBombsInput.GetComponentInChildren<TMP_InputField>().text.ToString());

        PosInitInt = int.Parse(PosInitInput.GetComponentInChildren<TMP_InputField>().text.ToString());
        
        if(PosInitInt >= MapGenerator.instance.size.x * MapGenerator.instance.size.y)
        {
            error.text = "Error: Posición inicial es mayor que el tamaño del tablero";
            return;
        }
        else if(PosInitInt < 0)
        {
            error.text = "Error: Posición inicial es menor que el tamaño del tablero";
            return;
        }
        else if(numRoomsInt > MapGenerator.instance.size.x * MapGenerator.instance.size.y)
        {
            error.text = "Error: El número de habitaciones es mayor que el tamaño del tablero";
            return;
        }
        else if(numRoomsInt < 0)
        {
            error.text = "Error: El número de habitaciones es menor que el tamaño del tablero";
            return;
        }
        else
        {
            MapGenerator.instance.setInitPosition(PosInitInt);

            MapGenerator.instance.setNRooms(numRoomsInt);
            panel.SetActive(false);
            MapGenerator.instance.MazeGenerator();
        }
        
    }
}
