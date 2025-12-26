using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text _hotdogsCounter;
    [SerializeField] private HotdogMiner _minerPrefab;
    [SerializeField] private GameObject _vase;
    [SerializeField] private HotdogMiner _prefabLeft;
    [SerializeField] private HotdogMiner _prefabRight;
    [SerializeField] private float _spawnHeight = 1f;
    [SerializeField] private float _xRotation = 0f;
    [SerializeField] private float _yRotation = 0f;
    [SerializeField] private float _zRotation = 0f;
    private Plane _spawnPlane = new Plane(Vector3.up, Vector3.zero);
    private List<HotdogMiner> _miners = new();
    private int _hotdogs = 0;


    void Start()
    {
        _miners.Add(GetComponent<HotdogMiner>());
    }

    void Update()
    {
        if (IsPointerOverUI()) return;

        if (Input.GetMouseButtonDown(0) && _prefabLeft != null)
            SpawnPrefab(_prefabLeft);

        if (Input.GetMouseButtonDown(1) && _prefabRight != null)
            SpawnPrefab(_prefabRight);


        foreach (var miner in _miners)
        {
            _hotdogs += miner.TakeHotdogs();
        }
        _hotdogsCounter.text = $"HOTDOGS \n {_hotdogs}";
    }
    void SpawnPrefab(HotdogMiner prefab)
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

            HotdogMiner dog =Instantiate(prefab, hitPoint, rotation);
            _miners.Add(dog);
        }
        else
        {
            // Запасной вариант: на расстоянии 10 единиц от камеры
            Vector3 spawnPos = ray.GetPoint(10f);
            spawnPos.y = _spawnHeight;
            Quaternion rotation = Quaternion.Euler(_xRotation, _yRotation, _zRotation);
            HotdogMiner dog = Instantiate(prefab, spawnPos, rotation);
            _miners.Add(dog);
        }
    }
    bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;
        return EventSystem.current.IsPointerOverGameObject();
    }
}
