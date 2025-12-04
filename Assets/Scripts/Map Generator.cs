using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    //Declaracion de clase interna

    public class Cell
    {
        public bool visited = false;
        public bool [] status = new bool[4];
    }

    [SerializeField] public Vector2Int size; //Tamaño del tablero
    [SerializeField] private int initPosition = 0;
    [SerializeField] GameObject room;
    [SerializeField] private Vector2 roomSize;
    [SerializeField] private int nRooms;

    List<Cell> board;

    public static MapGenerator instance;

    public void setNRooms(int nRooms)
    {
        this.nRooms = nRooms;
    }

    public void setInitPosition(int initPosition)
    {
        this.initPosition = initPosition;
    }


    private void Start()
    {
        instance = this;
        
    }

    public void MazeGenerator()
    {
        board = new List<Cell>();

        for(int i = 0; i < size.x; i++)
        {
            for(int j = 0; j < size.y; j++)
            {
                board.Add(new Cell());
            }
        }

        int currentCell = initPosition;

        Stack<int> path = new Stack<int>(); //Pila

        int num = 1;

        while(num < nRooms)
        {
            num++;
            board[currentCell].visited = true;

            //Comprobar si hay vecinos
            List<int> neighbours = CheckNeighbours(currentCell);

            if(neighbours.Count == 0) //Si no hay vecinos
            {
                if(path.Count == 0) // Si no hay mas camino que probar
                {
                    break;
                }
                else
                {
                    currentCell = path.Pop(); //Pop saca 1 elemento de la Pila
                }
            }
            else //Si hay vecinos
            {
                path.Push(currentCell);
                
                int newCell = neighbours[Random.Range(0, neighbours.Count)];

                if(newCell > currentCell) //Derecha o arriba
                {
                    if(newCell -1 == currentCell) //Derecha
                    {
                        board[currentCell].status[3] = true;
                        board[newCell].status[2] = true;
                    }
                    else //Arriba
                    {
                        board[currentCell].status[0] = true;
                        board[newCell].status[1] = true;
                    }
                }
                else //Izquierda o abajo
                {
                    if(newCell +1 == currentCell) //Izquierda
                    {
                        board[currentCell].status[2] = true;
                        board[newCell].status[3] = true;
                    }
                    else //Abajo
                    {
                        board[currentCell].status[1] = true;
                        board[newCell].status[0] = true;
                    }
                }

                currentCell = newCell; // Actualizamos el valor de la celda actual
            }

        }

        DungeonGenerator();
    }

    private void DungeonGenerator()
    {
        for(int i = 0; i < size.x; i++)
        {
            for(int j = 0; j < size.y; j++)
            {
                var newRoom = Instantiate(room, new Vector3( i * roomSize.x, 0, j * roomSize.y), Quaternion.identity, transform).GetComponent<Room>();
                newRoom.UpdateRoom(board[i + j * size.x].status);
            }
        }
    }

    private List<int> CheckNeighbours(int cell)
    {
        List<int> neighbours = new List<int>();

        if(cell - size.x > 0 && !board[cell - size.x].visited)  // Comprobamos Down
        {
            neighbours.Add(cell - size.x);
        }

        if(cell + size.x < board.Count && !board[cell + size.x].visited) // Comprobamos Top
        {
            neighbours.Add(cell + size.x);
        }

        if(cell % size.x != 0 && !board[cell - 1].visited) // Comprobamos Left
        {
            neighbours.Add(cell - 1);
        }

        if((cell + 1) % size.x != 0 && !board[cell + 1].visited) // Comprobamos Left
        {
            neighbours.Add(cell + 1);
        }

        return neighbours;
    }
}
