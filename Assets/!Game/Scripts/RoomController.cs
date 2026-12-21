using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Дверные проемы (активны, если есть сосед)")]
    public GameObject doorNorth; // +Z
    public GameObject doorSouth; // -Z
    public GameObject doorEast;  // +X
    public GameObject doorWest;  // -X

    [Header("Глухие стены (активны, если соседа нет)")]
    public GameObject wallNorth;
    public GameObject wallSouth;
    public GameObject wallEast;
    public GameObject wallWest;

    public void SetupDoors(bool north, bool south, bool east, bool west)
    {
        doorNorth.SetActive(north);
        wallNorth.SetActive(!north);

        doorSouth.SetActive(south);
        wallSouth.SetActive(!south);

        doorEast.SetActive(east);
        wallEast.SetActive(!east);

        doorWest.SetActive(west);
        wallWest.SetActive(!west);
    }
}
