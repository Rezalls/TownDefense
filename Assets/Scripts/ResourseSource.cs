using System.Resources;
using UnityEngine;

public class ResourseSource : MonoBehaviour
{
    public ResourseSource _manager;
    [SerializeField] private float _intervalInSecond = 5f;
    [SerializeField] private int _resourcesPerCycle = 1;

    void OnEnable()
    {
        if (_manager != null && IsInvoking(nameof(AddResources)))
        {
            InvokeRepeating(nameof(AddResources), 0f, _intervalInSecond);
        }
        
    }
    void OnDisable()
    {
        CancelInvoke(nameof(AddResources));
    }
    void AddResources(int resourcesPerCycle)
    {
        _manager?.AddResources(_resourcesPerCycle);
    }

}
