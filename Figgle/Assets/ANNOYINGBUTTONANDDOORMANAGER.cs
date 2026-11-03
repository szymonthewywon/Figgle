using UnityEngine;

public class ANNOYINGBUTTONANDDOORMANAGER : MonoBehaviour
{
    public int buttonsleft = 3;
    [SerializeField] private GameObject door;

    void Update()
    {
        if (buttonsleft <= 0)
        {
            door.SetActive(false);
        }
    }

    public void ButtonPressed()
    {
        buttonsleft--;
    }

}
