using UnityEngine;

public class Room : MonoBehaviour
{
    [SerializeField] private GameObject doorNorth;
    [SerializeField] private GameObject doorSouth;
    [SerializeField] private GameObject doorEast;
    [SerializeField] private GameObject doorWest;

    public void SetDoorsActive(bool north, bool south, bool east, bool west)
    {
        doorNorth.SetActive(north);
        doorSouth.SetActive(south);
        doorEast.SetActive(east);
        doorWest.SetActive(west);
    }
}