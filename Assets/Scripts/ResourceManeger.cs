using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class ResourceManeger : MonoBehaviour
{
    [SerializeReference] private TMP_Text _counter;
    private int _totalResource;

    public void AddResource(int amount)
    {
        _totalResource += amount;
        UpdateDisplay();
    }
    void UpdateDisplay()
    {
        if (_counter != null)
        {
            _counter.text = $"Resource: {_totalResource}";
        }
    }
    private void Start()
    {
        if (_counter == null)
        {
            Debug.LogWarning("pidor");
        }
    }
}
