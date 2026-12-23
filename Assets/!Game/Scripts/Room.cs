using UnityEngine;

public class Room : MonoBehaviour
{
    [Header("Объекты дверей в префабе комнаты")]
    [SerializeField] private GameObject doorNorth; // Дверь по оси +Z
    [SerializeField] private GameObject doorSouth; // Дверь по оси -Z
    [SerializeField] private GameObject doorEast;  // Дверь по оси +X
    [SerializeField] private GameObject doorWest;  // Дверь по оси -X

    public void SetDoorsActive(bool north, bool south, bool east, bool west)
    {
        doorNorth.SetActive(north);
        doorSouth.SetActive(south);
        doorEast.SetActive(east);
        doorWest.SetActive(west);
    }
}