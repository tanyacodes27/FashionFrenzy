using UnityEngine;

// The three kinds of clothing in the game
public enum ClothingType { Top, Bottom, Shoes }

// Put this script on every item that hangs on a rail (or sits on the shoe shelf).
[RequireComponent(typeof(BoxCollider2D))]   // makes Unity add a clickable box for you
public class ClothingItem : MonoBehaviour
{
    public ClothingType type;   // is this a Top, Bottom or Shoes?
    public Sprite wornSprite;   // the picture that appears ON the customer (from the Clothing folder)

    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    // Mouse moves over the item: make it a little bigger so the player knows it is clickable
    void OnMouseEnter()
    {
        transform.localScale = startScale * 1.08f;
    }

    // Mouse leaves the item: back to normal size
    void OnMouseExit()
    {
        transform.localScale = startScale;
    }

    // Player clicks the item: put it on the selected customer
    void OnMouseDown()
    {
        if (Customer.selected == null)
        {
            Debug.Log("Click a customer first!");
            return;
        }
        Customer.selected.Wear(type, wornSprite);
    }
}
