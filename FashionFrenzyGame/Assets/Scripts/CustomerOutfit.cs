using UnityEngine;

// Put this on the Zuri prefab and the Mia prefab (same object as Customer)
public class CustomerOutfit : MonoBehaviour
{
    [Header("Slots")]
    public SpriteRenderer topSlot;
    public SpriteRenderer bottomSlot;
    public SpriteRenderer shoesSlot;

    [Header("Wishlist (filled in by the Customer script)")]
    public Sprite wishTop;
    public Sprite wishBottom;
    public Sprite wishShoes;

    [Header("Timer")]
    public float timeLimit = 30f;    // seconds the customer will wait

    [Header("Status (watch these while testing)")]
    public bool canBeDressed = false;   // false until the customer has walked in
    public bool isServed = false;

    private float timeLeft;
    private bool timerRunning = false;  // starts when the customer arrives
    private Customer customerFlow;

    // 1 = full patience, 0 = none left (the patience bar reads this)
    public float PatienceFraction
    {
        get { return timeLimit > 0f ? timeLeft / timeLimit : 0f; }
    }

    // What the customer is wearing right now (empty = default outfit)
    private Sprite wornTop;
    private Sprite wornBottom;
    private Sprite wornShoes;

    // Remembers where each slot started (0 = top, 1 = bottom, 2 = shoes)
    private Vector3[] startPositions = new Vector3[3];
    private Vector3[] startScales = new Vector3[3];

    void Awake()
    {
        customerFlow = GetComponent<Customer>();

        for (int i = 0; i < 3; i++)
        {
            Transform slot = GetSlot((ClothingType)i).transform;
            startPositions[i] = slot.localPosition;
            startScales[i] = slot.localScale;
        }
    }

    void Start()
    {
        timeLeft = timeLimit;
    }

    // The Customer script calls this when the customer reaches their spot
    public void BeginWaiting()
    {
        // How long customers wait depends on the difficulty (set in the GameManager)
        timeLimit = GameManager.Instance.PatienceTime;
        timeLeft = timeLimit;
        isServed = false;
        canBeDressed = true;
        timerRunning = true;
    }

    void Update()
    {
        if (!timerRunning) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            timerRunning = false;
            canBeDressed = false;
            Debug.Log(name + " ran out of time");

            if (customerFlow != null) customerFlow.Leave();
        }
    }

    // The Customer script calls this when it picks a wishlist
    public void SetWishlist(Sprite top, Sprite bottom, Sprite shoes)
    {
        wishTop = top;
        wishBottom = bottom;
        wishShoes = shoes;
    }

    public void Wear(ClothingType type, Sprite wishlistIcon, Sprite clothing, Vector2 offset, float scale)
    {
        // Ignore drops on a customer who is already served or out of time
        if (!canBeDressed) return;

        SpriteRenderer slot = GetSlot(type);
        int i = (int)type;

        slot.sprite = clothing;
        slot.transform.localPosition = startPositions[i] + (Vector3)offset;
        slot.transform.localScale = startScales[i] * scale;

        if (type == ClothingType.Top) wornTop = wishlistIcon;
        else if (type == ClothingType.Bottom) wornBottom = wishlistIcon;
        else wornShoes = wishlistIcon;

        CheckOutfit();
    }

    void CheckOutfit()
    {
        // No wishlist yet, so nothing to compare with
        if (wishTop == null || wishBottom == null || wishShoes == null) return;

        if (wornTop == wishTop && wornBottom == wishBottom && wornShoes == wishShoes)
        {
            Serve();
        }
    }

    void Serve()
    {
        isServed = true;
        canBeDressed = false;
        timerRunning = false;

        int timeBonus = Mathf.RoundToInt(100f * timeLeft / timeLimit);
        int points = 100 + timeBonus;

        GameManager.Instance.AddDelight(points);
        Debug.Log(name + " served: +" + points + " (total " + GameManager.Instance.delightScore + ")");

        // Floating "+150" above the customer
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowFloatingText("+" + points, transform.position);
        }

        if (customerFlow != null) customerFlow.Leave();
    }

    SpriteRenderer GetSlot(ClothingType type)
    {
        if (type == ClothingType.Top) return topSlot;
        if (type == ClothingType.Bottom) return bottomSlot;
        return shoesSlot;
    }
}