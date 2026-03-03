using UnityEngine;
using System.Collections;

public class Coin : MonoBehaviour {
    public float rotateSpeed = 90f;
    
    void Update () {
        // Rotate around Y axis relative to self, but since object is rotated 90 on X, we might need to adjust based on desired visual effect.
        // If the cylinder is lying down (X=90), rotating around World Y makes it spin like a coin on a table.
        // Rotating around Self Z makes it roll.
        // Rotating around Self Y makes it spin like a coin flip.
        
        // Assuming we want a "pickup" spin effect (spinning around the vertical axis in world space)
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }
    
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if(GameManager.Instance)
                GameManager.Instance.AddCoin(1);
            Destroy(gameObject);
        }
    }
}
