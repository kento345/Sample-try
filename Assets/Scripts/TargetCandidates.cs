using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetCandidates : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public class DescendingComparer : IComparer<float>
    {
        public int Compare(float x, float y)
        {
            return y.CompareTo(x);
        }
    }

    /// <summary>
    /// ターゲット中の敵
    /// </summary>
    public List<Enemy> targets => targetCandidate_;

    /// <summary>
    /// プレイヤー
    /// </summary>
    [SerializeField]
    private PlayerManager player_ = null;

    /// <summary>
    /// 敵リスト
    /// </summary>
    [SerializeField]
    private Enemies enemies_ = null;

    /// <summary>
    /// ターゲット候補
    /// </summary>
    private List<Enemy> targetCandidate_ = new List<Enemy>();

    /// <summary>
    /// ターゲットのインデックスを取得する
    /// </summary>
    /// <returns>ターゲットしている敵のインデックス</returns>
    public void UpdateTarget()
    {
        // プレイヤーの向きを単位ベクトルで取得する
        var playerForward = player_.transform.forward;
        // プレイヤーの視野角の Cos 値
        var playerViewCos = Mathf.Cos(player_.viewRadian);

        // ターゲット可能な敵の一覧を更新する
        var list = new List<(Enemy enemy, float dot, float dist)>();

        var comparer = new DescendingComparer();
        var temp = new SortedDictionary<float, Enemy>(comparer);
        for (int i = 0; i < enemies_.enemies.Length; ++i)
        {
            // プレイヤーから敵までの向きを単位ベクトルで取得する
            var playerToEnemy = (enemies_.enemies[i].transform.position - player_.transform.position).normalized;

            // 内積を取得する
            var dot = Vector3.Dot(playerForward, playerToEnemy);

            // 内積の結果がプレイヤーの視野角より大きい場合はターゲット出来る
            if (playerViewCos <= dot)
            {
                list.Add((enemies_.enemies[i], dot, Vector3.Distance(player_.transform.position, enemies_.enemies[i].transform.position)));
            }
        }

        ClearTarget();

        if (list.Count == 0)
        {
            return;
        }

        // ターゲット候補をソートする
        list.Sort((x, y) =>
        {
            // 内積で降順にソートする
            // 内積が同じ場合は距離で昇順にソートする
            if (x.dot < y.dot) { return 1; }
            else if (x.dot > y.dot) { return -1; }
            else { return x.dist.CompareTo(y.dist); }
        });

        foreach (var d in list)
        {
            d.enemy.SetTarget(true);
            targetCandidate_.Add(d.enemy);
            if (8 <= targetCandidate_.Count)
            {
                // ターゲット候補が8体以上になったら終了
                break;
            }
        }
    }

    /// <summary>
    /// ターゲットのインデックスを取得する
    /// </summary>
    /// <returns>ターゲットしている敵のインデックス</returns>
    public void ClearTarget()
    {
        foreach (var enemy in targetCandidate_)
        {
            enemy.SetTarget(false);
        }

        targetCandidate_.Clear();
    }


    private void LateUpdate()
    {
        if (player_.bullets.Count == 0)
        {
            return;
        }

        foreach (var bullet in player_.bullets)
        {
            foreach (var enemy in enemies_.enemies)
            {
                if (enemy == null)
                {
                    continue;
                }

                // 弾と敵の距離を取得
                var distance = Vector3.Distance(bullet.transform.position, enemy.transform.position);
                var size = bullet.transform.localScale.x + enemy.transform.localScale.x;
                if (distance <= size)
                {
                    // 敵にヒットしたらダメージを与える
                    enemy.Damage();
                    bullet.requestDestroy = true;
                }
            }
        }
    }
}