using UnityEngine;

// The three kinds of clothing in the game


// Put this on every clothing item hanging on the rails
public class DraggableClothing : MonoBehaviour
{
    public ClothingType type;       // choose Top, Bottom or Shoes in the Inspector
    public Sprite wishlistIcon;     // this item's picture from the thought bubble (Assets > WishlistIcons)
    public Sprite wornSprite;       // picture to show on the customer

    [Header("Fit on the customer")]
    public Vector2 wornOffset;      // X: right/left, Y: up/down
    public float wornScale = 1f;    // 1 = normal, 0.8 = smaller, 1.2 = bigger

    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;
    private Vector3 grabOffset;
    private int startOrder;
    private bool isDragging = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void OnMouseDown()
    {
        if (Time.timeScale == 0f) return;   // game is paused
        isDragging = true;

        startPosition = transform.position;
        startOrder = spriteRenderer.sortingOrder;
        spriteRenderer.sortingOrder = 100;   // draw in front while dragging
        grabOffset = transform.position - MouseWorldPosition();
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;
        transform.position = MouseWorldPosition() + grabOffset;
    }

    void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;

        Collider2D[] hits = Physics2D.OverlapPointAll(MouseWorldPosition());

        foreach (Collider2D hit in hits)
        {
            CustomerOutfit customer = hit.GetComponentInParent<CustomerOutfit>();

            if (customer != null)
            {
                if (wishlistIcon == null)
                {
                    Debug.LogWarning(name + " has no Wishlist Icon, so it can never match a wishlist.");
                }

                Sprite spriteToWear = wornSprite != null ? wornSprite : spriteRenderer.sprite;
                customer.Wear(type, wishlistIcon, spriteToWear, wornOffset, wornScale);
                break;
            }
        }

        // The item always goes back to its place on the rail
        transform.position = startPosition;
        spriteRenderer.sortingOrder = startOrder;
    }

    Vector3 MouseWorldPosition()
    {
        Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;
        return position;
    }
}