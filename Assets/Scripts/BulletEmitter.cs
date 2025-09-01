using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BulletEmitter : MonoBehaviour
{
    /// <summary>
    /// 弾の数
    /// </summary>
    public const int BulletNum = 8;

    /// <summary>
    /// 弾のプレハブ
    /// </summary>
    [SerializeField]
    private BulletManager prefab_ = null;

    /// <summary>
    /// 弾
    /// </summary>
    private List<BulletManager> bullets_ = new List<BulletManager>();
    public List<BulletManager> bullets => bullets_;

    /// <summary>
    /// 
    /// </summary>
    private void RemoveBullet(BulletManager bullet)
    {
        bullets_.Remove(bullet);
    }

    /// <summary>
    /// 弾を発生させる
    /// </summary>
    /// <param name="matrix">発生向きを表す行列</param>
    public void Emit(Matrix4x4 matrix, TargetCandidates targetCandidates)
    {
        // 前方向きは行列から直接取得する
        Vector3 forward = matrix.GetColumn(2);
        // 座標も行列から取得する
        Vector3 position = matrix.GetColumn(3);
        // 発生位置
        Vector4 basePosition = forward + position;
        basePosition.w = 1.0f;

        Func<int, GameObject> getTarget = (int i) =>
        {
            if (targetCandidates.targets.Count == 0)
            {
                return null;
            }

            var index = i % targetCandidates.targets.Count;
            return targetCandidates.targets[index].gameObject;
        };

        var count = bullets_.Count;
        bullets_.AddRange(new BulletManager[BulletNum]);

        // 各弾を生成する
        for (int i = count; i < count + BulletNum; ++i)
        {
            bullets_[i] = Instantiate(prefab_);

            var rotZ = Matrix4x4.Rotate(Quaternion.Euler(0, 0, i * 45));
            var rotY = Matrix4x4.Rotate(Quaternion.Euler(0, 90, 0));

            var mat = matrix * rotZ * rotY;
            mat.SetColumn(3, basePosition);
            bullets_[i].Init(mat, getTarget(i), transform, RemoveBullet);
        }
    }

}
