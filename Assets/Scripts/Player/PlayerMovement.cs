using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;
using Unity.Netcode.Components;

public class PlayerMovement : NetworkBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 10f;

    [SerializeField] private float aimDeadZone = 0.2f;

    private Vector2 moveInput;
    private Vector2 lookInput;

    public Vector2 MoveInput => moveInput;
    public Vector2 LookInput => lookInput;
    public bool IsMoving => isMoving;
    public bool NetworkIsMoving => networkIsMoving.Value;

    private bool isMoving;
    private bool isKnockbackActive; 

    private NetworkVariable<bool> networkIsMoving = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private NetworkVariable<bool> isFacingLeft = new NetworkVariable<bool>(
        false, 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Owner
    );

    private Rigidbody2D rb;
    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    public override void OnNetworkSpawn()
    {
        isFacingLeft.OnValueChanged += OnFacingDirectionChanged;
    }

    public override void OnNetworkDespawn()
    {
        isFacingLeft.OnValueChanged -= OnFacingDirectionChanged;
    }

    private void OnFacingDirectionChanged(bool previousValue, bool newValue)
    {
        Vector3 scale = transform.localScale;
        scale.x = newValue ? -1f : 1f;
        transform.localScale = scale;
    }

    public Vector2 GetAimDirection()
    {
        if (!IsOwner) return Vector2.zero;

        #if UNITY_ANDROID || UNITY_IOS
            if(lookInput.sqrMagnitude > aimDeadZone * aimDeadZone)
                return lookInput.normalized;

            return Vector2.zero;
        
        #else
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
                if (mainCamera == null) return Vector2.zero;
            }

            Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);
            return ((Vector2)mouseWorldPosition - (Vector2)transform.position).normalized;

        #endif
    }


    // Procesa el input del stick o teclado para el movimiento
    public void OnMove(InputAction.CallbackContext context)
    {
        if (!IsOwner) return;
        moveInput = Vector2.ClampMagnitude(context.ReadValue<Vector2>(), 1f);
    }

    public void SetMoveInput(Vector2 input)
    {
        if (!IsOwner)
            return;

        moveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void SetLookInput(Vector2 input)
    {
        if (!IsOwner)
            return;

        lookInput = Vector2.ClampMagnitude(input, 1f);
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;

        if (isKnockbackActive)
            return;

        Vector2 targetVelocity = moveInput * moveSpeed;
        
        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        isMoving = moveInput.sqrMagnitude > 0.01f;
        networkIsMoving.Value = isMoving;
        
        #if UNITY_ANDROID || UNITY_IOS
            Vector2 direction = GetAimDirection();

            if (direction == Vector2.zero)
                direction = moveInput;

            if (direction.x < -0.01f && !isFacingLeft.Value)
                isFacingLeft.Value = true;
            else if (direction.x > 0.01f && isFacingLeft.Value)
                isFacingLeft.Value = false;

        #else
            float mouseX = GetAimDirection().x;
            
            if(mouseX < 0.01f && !isFacingLeft.Value)
                isFacingLeft.Value = true;
            else if(mouseX > -0.01f && isFacingLeft.Value)
                isFacingLeft.Value = false;

        #endif
    }

    // Aplica una fuerza de empuje externa interrumpiendo el control manual del jugador
    public void ApplyKnockback(Vector2 direction, float knockbackForce)
    {
        if (!IsOwner) return;
        StopAllCoroutines(); 
        StartCoroutine(KnockbackRoutine(direction, knockbackForce));
    }

    // Corrutina encargada de aplicar el impulso físico del impacto recibido
    private IEnumerator KnockbackRoutine(Vector2 direction, float knockbackForce)
    {
        isKnockbackActive = true;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.15f);

        rb.linearVelocity = Vector2.zero;
        isKnockbackActive = false;
    }

    [ClientRpc]
    public void SpawnTeleportClientRpc(Vector3 position)
    {
        if (!IsOwner)
            return;

        transform.position = position;
    }
}
