using UnityEngine;
using UnityEngine.InputSystem;

public class LightController : MonoBehaviour
{
    [SerializeField] private GameObject lightsParent;

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            lightsParent.SetActive(!lightsParent.activeSelf);
        }
    }
}