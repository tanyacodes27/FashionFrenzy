using UnityEngine;
using System.Collections;
using System.Collections.Generic;   // needed for List<>

// Put this on the main customer object (Zuri, Mia).
[RequireComponent(typeof(BoxCollider2D))]
public class Customer : MonoBehaviour
{
    // ---------- OLD CLICK SELECTION (not used any more, safe to delete later) ----------
    public static Customer selected;

    // Every customer that currently exists, so two never wish for the same outfit
    private static List<Customer> allCustomers = new List<Customer>();

    // ---------- THINGS YOU DRAG IN (Inspector) ----------
    [Header("Clothing layers: drag the child objects here")]
    public SpriteRenderer topRenderer;
    public SpriteRenderer bottomRenderer;
    public SpriteRenderer shoesRenderer;

    [Header("Thought bubble icons: size 3. Element 0 = top, 1 = bottom, 2 = shoes")]
    public SpriteRenderer[] bubbleIcons;

    [Header("Hidden while walking: drag these child objects in")]
    public GameObject thoughtBubble;
    public GameObject patienceBar;

    [Header("Walking")]
    public float walkSpeed = 35f;            // units per second (your world is big, so this is high)
    public float pauseBeforeLeaving = 1.5f;  // seconds to enjoy the result before walking out

    // ---------- FILLED IN BY THE GAME (look at them while playing) ----------
    [Header("What the customer WANTS")]
    public ClothingOption wishTop;
    public ClothingOption wishBottom;
    public ClothingOption wishShoes;

    [Header("What the customer is WEARING")]
    public Sprite currentTop;
    public Sprite currentBottom;
    public Sprite currentShoes;

    private Vector3 startScale;
    private CustomerOutfit outfit;
    private CustomerSpawner spawner;
    private Vector3 doorPosition;
    private bool usesLeftSpot;
    private bool isLeaving = false;

    void Awake()
    {
        outfit = GetComponent<CustomerOutfit>();
    }

    void OnEnable()
    {
        allCustomers.Add(this);
    }

    void OnDisable()
    {
        allCustomers.Remove(this);
    }

    void Start()
    {
        startScale = transform.localScale;

        // Remember the default outfit the customer arrives in
        currentTop = topRenderer.sprite;
        currentBottom = bottomRenderer.sprite;
        currentShoes = shoesRenderer.sprite;
    }

    // ---------- WALKING IN AND OUT ----------

    // The spawner calls this right after creating the customer
    public void StartVisit(CustomerSpawner theSpawner, Transform spot, Transform door, bool isLeftSpot)
    {
        spawner = theSpawner;
        usesLeftSpot = isLeftSpot;
        doorPosition = Flat(door.position);

        StartCoroutine(VisitRoutine(Flat(spot.position)));
    }

    IEnumerator VisitRoutine(Vector3 spotPosition)
    {
        // While walking: no bubble, no bar, nobody can dress them
        ShowWaitingUI(false);
        outfit.canBeDressed = false;

        yield return StartCoroutine(WalkTo(spotPosition));

        // Arrived: choose a wishlist, show it, start the patience timer
        NewWishlist();
        ShowWaitingUI(true);
        outfit.BeginWaiting();
    }

    // CustomerOutfit calls this when the customer is served or runs out of time
    public void Leave()
    {
        if (isLeaving) return;
        isLeaving = true;
        StartCoroutine(LeaveRoutine());
    }

    IEnumerator LeaveRoutine()
    {
        outfit.canBeDressed = false;

        yield return new WaitForSeconds(pauseBeforeLeaving);

        ShowWaitingUI(false);
        yield return StartCoroutine(WalkTo(doorPosition));

        if (spawner != null)
        {
            spawner.SpotFreed(usesLeftSpot);
        }

        // Tell the GameManager: was this customer served (true) or lost (false)?
        GameManager.Instance.CustomerFinished(outfit.isServed);

        Destroy(gameObject);
    }

    // Moves the customer in a straight line to the target
    IEnumerator WalkTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);
            yield return null;   // wait for the next frame
        }
        transform.position = target;
    }

    void ShowWaitingUI(bool show)
    {
        if (thoughtBubble != null) thoughtBubble.SetActive(show);
        if (patienceBar != null) patienceBar.SetActive(show);
    }

    // Keeps Z at 0 so clicks and dragging keep working
    Vector3 Flat(Vector3 position)
    {
        position.z = 0;
        return position;
    }

    // ---------- OLD CLICK SELECTION (safe to delete later) ----------
    void OnMouseDown()
    {
        Select();
    }

    public void Select()
    {
        if (selected != null)
        {
            selected.transform.localScale = selected.startScale;
        }
        selected = this;
        transform.localScale = startScale * 1.08f;
    }

    public void Wear(ClothingType type, Sprite sprite)
    {
        if (type == ClothingType.Top)
        {
            topRenderer.sprite = sprite;
            currentTop = sprite;
        }
        else if (type == ClothingType.Bottom)
        {
            bottomRenderer.sprite = sprite;
            currentBottom = sprite;
        }
        else
        {
            shoesRenderer.sprite = sprite;
            currentShoes = sprite;
        }
    }

    // ---------- WISHLIST ----------

    // Pick one random top, bottom and pair of shoes, then show them in the bubble.
    public void NewWishlist()
    {
        GameManager gm = GameManager.Instance;

        if (gm == null)
        {
            Debug.LogError("There is no GameManager in the scene. Create an empty object, name it GameManager and add the GameManager script.");
            return;
        }
        if (gm.tops.Length == 0 || gm.bottoms.Length == 0 || gm.shoes.Length == 0)
        {
            Debug.LogError("The GameManager clothing lists are empty. Fill in Tops, Bottoms and Shoes in the Inspector.");
            return;
        }

        // Try up to 20 times to find an outfit that no other customer already wants
        for (int attempt = 0; attempt < 20; attempt++)
        {
            wishTop = gm.tops[Random.Range(0, gm.tops.Length)];
            wishBottom = gm.bottoms[Random.Range(0, gm.bottoms.Length)];
            wishShoes = gm.shoes[Random.Range(0, gm.shoes.Length)];

            if (!SameAsAnotherCustomer())
            {
                break;
            }
        }

        ShowWishlist();
    }

    private bool SameAsAnotherCustomer()
    {
        foreach (Customer other in allCustomers)
        {
            if (other != this
                && other.wishTop == wishTop
                && other.wishBottom == wishBottom
                && other.wishShoes == wishShoes)
            {
                return true;
            }
        }
        return false;
    }

    // Put the three icons into the thought bubble
    private void ShowWishlist()
    {
        if (bubbleIcons == null || bubbleIcons.Length < 3)
        {
            Debug.LogWarning("Customer needs 3 Bubble Icons (Icon1, Icon2, Icon3) in the Inspector.");
            return;
        }
        bubbleIcons[0].sprite = wishTop.icon;
        bubbleIcons[1].sprite = wishBottom.icon;
        bubbleIcons[2].sprite = wishShoes.icon;

        // Tell CustomerOutfit what this customer wants
        CustomerOutfit outfitScript = GetComponent<CustomerOutfit>();
        if (outfitScript != null)
        {
            outfitScript.SetWishlist(wishTop.icon, wishBottom.icon, wishShoes.icon);
        }
    }
}