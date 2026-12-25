using UnityEngine;
using System.Collections.Generic;

public class Room : MonoBehaviour
{
    [SerializeField] private GameObject doorNorth;
    [SerializeField] private GameObject doorSouth;
    [SerializeField] private GameObject doorEast;
    [SerializeField] private GameObject doorWest;

    // Автоматически найденные двери в иерархии
    private List<Door> _allDoors = new List<Door>();

    private void Awake()
    {
        FindAllDoors();
    }

    private void FindAllDoors()
    {
        _allDoors.Clear();

        // Находим ВСЕ компоненты Door в иерархии этой комнаты (включая вложенные)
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

    // Блокировка ВСЕХ дверей в этой комнате
    public void LockAllDoors()
    {
        foreach (Door door in _allDoors)
        {
            if (door != null)
            {
                door.Lock();
            }
        }
        Debug.Log($"[Room] {gameObject.name}: все двери заблокированы ({_allDoors.Count} шт.)");
    }

    // Разблокировка ВСЕХ дверей в этой комнате
    public void UnlockAllDoors()
    {
        foreach (Door door in _allDoors)
        {
            if (door != null)
            {
                door.Unlock();
            }
        }
        Debug.Log($"[Room] {gameObject.name}: все двери разблокированы ({_allDoors.Count} шт.)");
    }
}