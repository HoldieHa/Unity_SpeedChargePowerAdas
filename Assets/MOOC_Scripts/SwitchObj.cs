using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleGroupByKey : MonoBehaviour
{
    public GameObject groupA;
    public GameObject groupB;

    private bool showA = true;

    void Start()
    {
        Apply();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
        {
            showA = !showA;
            Apply();
        }
    }

    void Apply()
    {
        if (groupA) groupA.SetActive(showA);
        if (groupB) groupB.SetActive(!showA);
    }
}