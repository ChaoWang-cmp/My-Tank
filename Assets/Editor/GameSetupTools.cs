using UnityEngine;
using UnityEditor;
using UnityEngine.UI; // 引入 UI 命名空间
using System.IO;

public class GameSetupTools : EditorWindow
{
    [MenuItem("TankGame/Setup Coin & Manager")]
    public static void SetupGame()
    {
        SetupCoin();
        SetupGameManager();
        Debug.Log("Game Setup Complete! Coin Prefab created and GameManager setup.");
    }

    static void SetupCoin()
    {
        // 1. Create Coin Object
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        
        // 2. Adjust Transform
        coin.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // Face camera if needed, or flat
        
        // 3. Add Material (Yellow)
        Material coinMat = new Material(Shader.Find("Standard"));
        coinMat.color = Color.yellow;
        if (!Directory.Exists("Assets/Materials")) Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.CreateAsset(coinMat, "Assets/Materials/CoinMaterial.mat");
        coin.GetComponent<Renderer>().material = coinMat;

        // 4. Add Logic
        coin.AddComponent<Coin>();
        
        // 5. Set Trigger
        coin.GetComponent<Collider>().isTrigger = true;

        // 6. Save as Prefab
        if (!Directory.Exists("Assets/Prefabs")) Directory.CreateDirectory("Assets/Prefabs");
        string prefabPath = "Assets/Prefabs/Coin.prefab";
        
        // 兼容 Unity 2017.4 的 API
#if UNITY_2018_3_OR_NEWER
        PrefabUtility.SaveAsPrefabAsset(coin, prefabPath);
#else
        PrefabUtility.CreatePrefab(prefabPath, coin);
#endif
        
        // 7. Clean up scene object (optional, kept for reference)
        // DestroyImmediate(coin); 
        Debug.Log("Coin Prefab saved to: " + prefabPath);
    }

    static void SetupGameManager()
    {
        // 1. Find or Create GameManager
        GameObject gm = GameObject.Find("GameManager");
        if (gm == null)
        {
            gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }
        
        GameManager gmScript = gm.GetComponent<GameManager>();

        // 2. Link Enemy Prefab (Try to find it)
        // Note: User needs to assign this manually usually, or we search specifically
        // gmScript.enemyPrefab = ...; 

        // 3. Create UI if missing
        if (GameObject.FindObjectOfType<Canvas>() == null)
        {
            GameObject canvasGO = new GameObject("Canvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>();
            canvasGO.AddComponent<GraphicRaycaster>();
            
            GameObject textGO = new GameObject("CoinText");
            textGO.transform.SetParent(canvasGO.transform, false);
            UnityEngine.UI.Text text = textGO.AddComponent<UnityEngine.UI.Text>();
            text.text = "Coins: 0";
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.color = Color.white;
            text.fontSize = 24;
            text.alignment = TextAnchor.UpperLeft;
            
            RectTransform rt = text.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -20);
            rt.sizeDelta = new Vector2(200, 50);

            gmScript.coinText = text;
        }
        else
        {
            // Try to find existing text
            if (gmScript.coinText == null)
            {
                gmScript.coinText = GameObject.FindObjectOfType<UnityEngine.UI.Text>();
            }
        }
    }
}
