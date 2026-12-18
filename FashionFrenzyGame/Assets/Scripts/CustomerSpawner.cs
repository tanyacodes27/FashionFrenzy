using UnityEngine;
using System.Collections;

// Put this on an empty object called Spawner.
// It sends customers in, one per free spot. Mia comes in from the right, Zuri from the left.
public class CustomerSpawner : MonoBehaviour
{
    [Header("Prefabs (from Assets > Prefabs)")]
    public GameObject zuriPrefab;    // always stands at the left spot
    public GameObject miaPrefab;     // always stands at the right spot

    [Header("Places (from Points in the Hierarchy)")]
    public Transform spotLeft;
    public Transform spotRight;
    public Transform doorPoint;      // Door_Spot: Zuri walks in and out here (left)
    public Transform entranceRight;  // Entrance_Right: Mia walks in and out here (off-screen right)

    [Header("Settings")]
    public float delayBetween = 2f;  // seconds to wait before the next customer
    public float bannerSeconds = 2f; // how long the "Level 1" banner shows before the first customer
    // The number of customers comes from the GameManager (Total Customers)

    private int totalCustomers;

    // Is somebody using this spot right now?
    private bool leftTaken = false;
    private bool rightTaken = false;

    private int spawned = 0;

    void Start()
    {
        totalCustomers = GameManager.Instance.totalCustomers;
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        // Show the level banner, then wait before the first customer
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowBanner("Level 1 - " + GameSettings.DifficultyName(), bannerSeconds);
        }
        yield return new WaitForSeconds(bannerSeconds);

        while (spawned < totalCustomers)
        {
            // Wait until at least one spot is free
            yield return new WaitUntil(() => !leftTaken || !rightTaken);

            // Then wait a moment before the next customer arrives
            yield return new WaitForSeconds(delayBetween);

            // Mia's spot is checked first, so she goes first
            if (!rightTaken)
            {
                Spawn(miaPrefab, spotRight, entranceRight, false);
            }
            else
            {
                Spawn(zuriPrefab, spotLeft, doorPoint, true);
            }

            spawned++;
        }
    }

    void Spawn(GameObject prefab, Transform spot, Transform entrance, bool isLeftSpot)
    {
        // Appear at the entrance (Z is always 0 so clicks and dragging work)
        Vector3 startPosition = entrance.position;
        startPosition.z = 0;

        GameObject newCustomer = Instantiate(prefab, startPosition, Quaternion.identity);

        if (isLeftSpot) leftTaken = true;
        else rightTaken = true;

        Customer customer = newCustomer.GetComponent<Customer>();
        customer.StartVisit(this, spot, entrance, isLeftSpot);
    }

    // The customer calls this when they have walked back out
    public void SpotFreed(bool wasLeftSpot)
    {
        if (wasLeftSpot) leftTaken = false;
        else rightTaken = false;
    }
}