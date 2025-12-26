using UnityEngine;
using UnityEngine.EventSystems;

public class UnitsSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _prefabLeft;
    [SerializeField] private GameObject _prefabRight;
    [SerializeField] private float _spawnHeight = 1f;
    [SerializeField] private float _xRotation = 0f;
    [SerializeField] private float _yRotation = 0f;
    [SerializeField] private float _zRotation = 0f;
    private Plane _spawnPlane = new Plane(Vector3.up, Vector3.zero);
    void Update()
    {
        if (IsPointerOverUI()) return;

        if (Input.GetMouseButtonDown(0) && _prefabLeft != null)
            SpawnPrefab(_prefabLeft);
        
        if (Input.GetMouseButtonDown(1) && _prefabRight != null)
            SpawnPrefab(_prefabRight);
    }
    void SpawnPrefab(GameObject prefab)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distance;

        if (_spawnPlane.Raycast(ray, out distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            
            // Поднимаем объект на заданную высоту
            hitPoint.y += _spawnHeight;
            
            // Создаём поворот
            Quaternion rotation = Quaternion.Euler(_xRotation, _yRotation, _zRotation);
            
            Instantiate(prefab, hitPoint, rotation);
        }
        else
        {
            // Запасной вариант: на расстоянии 10 единиц от камеры
            Vector3 spawnPos = ray.GetPoint(10f);
            spawnPos.y = _spawnHeight;
            Quaternion rotation = Quaternion.Euler(_xRotation, _yRotation, _zRotation);
            Instantiate(prefab, spawnPos, rotation);
        }
    }

    bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        return EventSystem.current.IsPointerOverGameObject();
    }
}
