using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemies : MonoBehaviour
{
    /// <summary>
    /// 敵の数
    /// </summary>
    public const int EnemyNum = 24;

    /// <summary>
    /// ターゲット候補を取得する
    /// </summary>
    public Enemy[] enemies => enemies_;

    /// <summary>
    /// 敵プレハブ
    /// </summary>
    [SerializeField]
    private Enemy prefab_ = null;

    /// <summary>
    /// 敵リスト
    /// </summary>
    private Enemy[] enemies_ = new Enemy[EnemyNum];

    /// <summary>
    /// 初期化
    /// </summary>
    void Start()
    {
        // ターゲット可能な敵の一覧を更新する
        for (int i = 0; i < enemies_.Length; ++i)
        {
            enemies_[i] = Instantiate<Enemy>(prefab_, this.transform);
            enemies_[i].initializePosition(new Vector3(Random.Range(-20, 20), Random.Range(8, 12), Random.Range(15, 20)));
        }
    }
}