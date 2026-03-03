using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;
    
    public Text coinText;
    public GameObject enemyPrefab;
    
    private int coins = 0;
    
    void Awake () {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    void Start() {
        UpdateUI();
        SetupCamera();
    }
    
    void SetupCamera() {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if(player && Camera.main) {
             ThirdPersonCamera tpc = Camera.main.GetComponent<ThirdPersonCamera>();
             if(tpc == null) tpc = Camera.main.gameObject.AddComponent<ThirdPersonCamera>();
             tpc.target = player.transform;
        }
    }
    
    public void AddCoin(int amount) {
        coins += amount;
        UpdateUI();
    }
    
    void UpdateUI() {
        if (coinText) coinText.text = "Coins: " + coins;
    }
    
    public void RespawnEnemy() {
        StartCoroutine(RespawnRoutine());
    }
    
    IEnumerator RespawnRoutine() {
        yield return new WaitForSeconds(2f);
        Vector3 spawnPos = new Vector3(Random.Range(-30, 30), 0, Random.Range(-30, 30));
        if (enemyPrefab)
             Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
