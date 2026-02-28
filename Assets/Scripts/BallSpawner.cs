using UnityEngine;

/// <summary>
/// マウスクリックでボール（プレハブ）を生成するクラス
/// Unityの最も強力でシンプルな機能「Instantiate（動的生成）」と
/// 「Rigidbody（物理演算）」の組み合わせを体験するサンプルです。
/// </summary>
public class BallSpawner : MonoBehaviour
{
    [Header("生成するボールのプレハブを割り当ててください")]
    public GameObject ballPrefab;

    [Header("ボールを生成する高さ")]
    public float spawnHeight = 5f;

    void Update()
    {
        // 左クリック（マウスボタン0）が押された瞬間
        if (Input.GetMouseButtonDown(0))
        {
            SpawnBall();
        }
    }

    void SpawnBall()
    {
        // プレハブが設定されていない場合は警告を出して処理を中断
        if (ballPrefab == null)
        {
            Debug.LogWarning("ballPrefabが設定されていません。Inspectorからプレハブを割り当ててください。");
            return;
        }

        // カメラから見て少し前方のランダムな位置を計算
        float randomX = Random.Range(-3f, 3f);
        float randomZ = Random.Range(-3f, 3f);
        Vector3 spawnPosition = new Vector3(randomX, spawnHeight, randomZ);

        // ボールを生成 (対象プレハブ, 位置, 回転はそのまま)
        Instantiate(ballPrefab, spawnPosition, Quaternion.identity);

        Debug.Log("ボールを生成しました！");
    }
}
