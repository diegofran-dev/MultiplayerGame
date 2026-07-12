using UnityEngine;

public class YSort : MonoBehaviour
{
    [SerializeField] private bool isStatic = false;
    [SerializeField] private float offset = 0f;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        UpdateSorting();
        
        if (isStatic)
            Destroy(this);
    }

    private void LateUpdate()
    {
        UpdateSorting();
    }

    private void UpdateSorting()
    {
        if (spriteRenderer == null) 
            return;

        spriteRenderer.sortingOrder = Mathf.RoundToInt((transform.position.y + offset) * -100f);
    }
}