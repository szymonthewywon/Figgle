using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class FiggeButtonDropdown : MonoBehaviour
{
    [SerializeField] private GameObject _dropdown;

    public void ToggleDropdown()
    {
        _dropdown.SetActive(!_dropdown.activeSelf);
    }
}


