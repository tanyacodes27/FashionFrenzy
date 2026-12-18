using UnityEngine;

// A tiny "data" class. It is NOT attached to any object.
// It just bundles two pictures that belong together:
//   worn = the picture that appears ON the customer (from the Clothing folder)
//   icon = the small picture that appears in the thought bubble (from the WishlistIcons folder)
[System.Serializable]   // this line makes it show up in the Inspector
public class ClothingOption
{
    public Sprite worn;
    public Sprite icon;
}
