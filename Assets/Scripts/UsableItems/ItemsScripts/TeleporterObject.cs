using UnityEngine;

public class TeleporterObject : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    void Start()
    {
        inventory = GameObject.FindGameObjectWithTag("GameController").GetComponent<Inventory>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            InventoryItem scriptableObj = Resources.Load<InventoryItem>("InventoryItems/Teleporter");
            inventory.AddItem(scriptableObj);
            Destroy(this.gameObject);
        }
    }
}
