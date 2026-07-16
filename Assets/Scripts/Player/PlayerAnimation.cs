using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private int swordLayer;
    private int bowLayer;

    // Hashes numéricos para optimizar el acceso a parámetros del Animator
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int DeathTriggerHash = Animator.StringToHash("Death");
    private static readonly int ResurrectTriggerHash = Animator.StringToHash("Resurrect");

    private Animator animator;
    private PlayerMovement movement;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        animator.SetBool(IsMovingHash, movement.NetworkIsMoving);
    }
    
    public void PlayDeath()
    {
        animator.SetTrigger(DeathTriggerHash);
    }

    public void PlayResurrect()
    {
        animator.SetTrigger(ResurrectTriggerHash);
    }
}
