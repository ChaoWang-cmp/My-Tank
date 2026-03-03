using UnityEngine;
using System.Collections;

public class TankAI : MonoBehaviour {

    public float moveSpeed = 5f;
    public float rotSpeed = 2f;
    public float fireRange = 15f;
    public float fireRate = 2f;
    public float minDistance = 8f; // Minimum distance to keep from player
    
    private Transform player;
    private TankAttack tankAttack;
    private float nextFireTime;
    private Rigidbody rb;

    void Start () {
        rb = GetComponent<Rigidbody>();
        tankAttack = GetComponent<TankAttack>();
        // Find player by tag "Player"
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }
	
    void FixedUpdate () {
        if (player == null) {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);
        
        // Rotate towards player
        Vector3 direction = (player.position - transform.position).normalized;
        if (direction != Vector3.zero) {
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotSpeed);
        }

        // Move logic:
        // - If too far (> fireRange), move closer.
        // - If too close (< minDistance), stop or back up slightly.
        // - Otherwise, stay put or move slowly.
        
        if (dist > fireRange * 0.8f) { // Move closer if outside 80% of fire range
             rb.linearVelocity = transform.forward * moveSpeed;
        } 
        else if (dist < minDistance) { // Too close! Back up or stop
             // Option 1: Just stop
             // rb.velocity = Vector3.zero;
             
             // Option 2: Back up slowly
             rb.linearVelocity = -transform.forward * (moveSpeed * 0.5f);
        }
        else {
             rb.linearVelocity = Vector3.zero;
        }

        // Fire logic
        if (dist < fireRange && Time.time > nextFireTime) {
            if (tankAttack) {
                tankAttack.Fire();
                nextFireTime = Time.time + fireRate;
            }
        }
    }
}
