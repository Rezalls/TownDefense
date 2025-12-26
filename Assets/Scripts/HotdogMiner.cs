using UnityEngine;
using System.Collections;
using TMPro;

public class HotdogMiner : MonoBehaviour
{
    //[SerializeField] private float _hp = 12f;
    [SerializeField] private int _hotdogsPerSeconds = 10;
    [SerializeField] private float _intervalSeconds = 1f;
    private int _totalHotdogs;

    private void Start()
    {
        StartCoroutine(HotdogsMiner());
    }
    IEnumerator HotdogsMiner()
    {
        while (true)
        {
            yield return new WaitForSeconds(_intervalSeconds);
            _totalHotdogs += _hotdogsPerSeconds;
            Debug.Log($"Хотдог получен! Ваще: {_totalHotdogs}");
        }
    }
    public int TakeHotdogs()
    {
        int curDogs = _totalHotdogs;
        _totalHotdogs = 0;
        return curDogs;
    }
}


