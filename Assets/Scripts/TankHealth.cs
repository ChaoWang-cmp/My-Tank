﻿using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class TankHealth : MonoBehaviour {

    public int hp = 100;
    public GameObject tankExplosion;
    public AudioClip tankExplosionAudio;

    public Slider hpSlider;
    public GameObject coinPrefab;

    private int hpTotal;

	// Use this for initialization
	void Start () {
	    hpTotal = hp;
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void TakeDamage() {
        if (hp <= 0) return;
        hp -= Random.Range(10, 20);
        if(hpSlider) hpSlider.value = (float)hp /hpTotal;
        if (hp <= 0) {//收到伤害之后 血量为0 控制死亡效果
            AudioSource.PlayClipAtPoint(tankExplosionAudio,transform.position);
            GameObject.Instantiate(tankExplosion, transform.position + Vector3.up, transform.rotation);
            
            if (gameObject.CompareTag("Enemy")) {
                if(coinPrefab) {
                    // Use prefab's original rotation, but set Y position to 0.25 (or keep prefab's Y if you prefer)
                    // Here we respect the user request: Y = 0.25, Rotation = Prefab's Rotation
                    Vector3 spawnPos = transform.position;
                    spawnPos.y = 0.25f; 
                    
                    Instantiate(coinPrefab, spawnPos, coinPrefab.transform.rotation);
                }
                if(GameManager.Instance) GameManager.Instance.RespawnEnemy();
            }

            GameObject.Destroy(this.gameObject);
        }
    }
}
