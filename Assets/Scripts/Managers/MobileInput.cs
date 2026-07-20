using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public FixedJoystick moveJoystick;
    public FixedJoystick aimJoystick;

    private PlayerMovement player;
    private PlayerInteraction interaction;

    private void Update()
    {
        if (player == null)
            return;

        Vector2 move = new Vector2(
            moveJoystick.Horizontal,
            moveJoystick.Vertical
        );

        Vector2 look = new Vector2(
            aimJoystick.Horizontal,
            aimJoystick.Vertical
        );

        player.SetMoveInput(move);
        player.SetLookInput(look);
    }

    public void SetPlayer(PlayerMovement playerMovement)
    {
        player = playerMovement;
        interaction = playerMovement.GetComponent<PlayerInteraction>();
    }

    public void Interact()
    {
        if (interaction != null)
            interaction.MobileInteract();
    }
}