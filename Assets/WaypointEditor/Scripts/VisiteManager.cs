using UnityEngine;
using UnityEngine.InputSystem;

public class VisiteManager : WorkshopManager
{
    protected override void Start()
    {
        base.Start();

        if (Player != null)
        {
            var playerInput = Player.GetComponent<PlayerInput>();
            if (playerInput != null)
                playerInput.actions.FindActionMap("Editor").Enable();
        }
    }
}