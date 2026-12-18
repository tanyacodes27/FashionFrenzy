using UnityEngine;

// Put this on the PatienceBar object inside Zuri / Mia.
// It makes the green bar shrink as the customer's patience runs out.
public class PatienceBar : MonoBehaviour
{
    public Transform fillPivot;         // the FillPivot object (the bar shrinks from here)
    public SpriteRenderer fillSprite;   // the Fill square (so we can change its colour)

    [Header("Colours")]
    public Color fullColor = new Color(0.35f, 0.85f, 0.4f);   // green
    public Color midColor = new Color(1f, 0.8f, 0.2f);        // yellow
    public Color lowColor = new Color(0.9f, 0.25f, 0.25f);    // red

    private CustomerOutfit customer;
    private Vector3 fullScale;

    void Start()
    {
        // Finds the CustomerOutfit on Zuri / Mia automatically
        customer = GetComponentInParent<CustomerOutfit>();
        fullScale = fillPivot.localScale;   // the size of a full bar
    }

    void Update()
    {
        if (customer == null) return;

        float fraction = customer.PatienceFraction;   // 1 = full, 0 = empty

        // Shrink the bar from the right
        fillPivot.localScale = new Vector3(fullScale.x * fraction, fullScale.y, fullScale.z);

        // Green, then yellow, then red
        if (fraction > 0.5f) fillSprite.color = fullColor;
        else if (fraction > 0.25f) fillSprite.color = midColor;
        else fillSprite.color = lowColor;
    }
}
