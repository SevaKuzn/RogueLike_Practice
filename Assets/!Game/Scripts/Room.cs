using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    [SerializeField] private GameObject doorNorth;
    [SerializeField] private GameObject doorSouth;
    [SerializeField] private GameObject doorEast;
    [SerializeField] private GameObject doorWest;
    private List<Door> _allDoors = new List<Door>();

    private void Awake()
    {
        FindAllDoors();
    }

    private void FindAllDoors()
    {
        _allDoors.Clear();

        Door[] doors = GetComponentsInChildren<Door>(true);
        _allDoors.AddRange(doors);

        Debug.Log($"[Room] {gameObject.name}: найдено {_allDoors.Count} дверей");
    }

    public void SetDoorsActive(bool north, bool south, bool east, bool west)
    {
        if (doorNorth != null) doorNorth.SetActive(north);
        if (doorSouth != null) doorSouth.SetActive(south);
        if (doorEast != null) doorEast.SetActive(east);
        if (doorWest != null) doorWest.SetActive(west);
    }

    public void LockAllDoors()
    {
        foreach (Door door in _allDoors)
        {
            if (door != null)
            {
                door.Lock();
            }
        }
    }
    public void UnlockAllDoors()
    {
        foreach (Door door in _allDoors)
        {
            if (door != null)
            {
                door.Unlock();
            }
        }
    }
}