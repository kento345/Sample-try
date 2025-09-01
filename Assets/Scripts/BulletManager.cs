using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    /// <summary>
    /// 削除リクエスト
    /// </summary>
    public bool requestDestroy { get; set; } = false;

    /// <summary>
    /// 移動向き
    /// </summary>
    private Matrix4x4 matrix_ = Matrix4x4.identity;

    /// <summary>
    /// 速度
    /// </summary>
    private float speed_ = 0.01f;

    /// <summary>
    /// 加速度
    /// </summary>
    private float accelerator_ = 0.005f;

    /// <summary>
    /// ターゲット位置
    /// </summary>
    private GameObject target_ = null;

    /// <summary>
    /// 
    /// </summary>
    private Vector3 dummyTargetPos_ = Vector3.zero;

    /// <summary>
    /// 
    /// </summary>
    private Action<BulletManager> onDestoryAction_ = null;


    /// <summary>
    /// 
    /// </summary>
    private void OnDestroy()
    {
        onDestoryAction_?.Invoke(this);
    }

    /// <summary>
    /// 弾挙動を初期化する
    /// </summary>
    /// <param name="matrix">射出姿勢</param>
    /// <param name="targetPosition">ターゲット位置</param>
    public void Init(Matrix4x4 matrix, GameObject target, Transform emitterTransform, Action<BulletManager> action)
    {
        matrix_ = matrix;
        var forward = matrix_.GetColumn(2);
        var pos = matrix_.GetColumn(3);

        transform.position = pos + forward;
        transform.rotation = matrix_.rotation;

        target_ = target;
        onDestoryAction_ = action;

        dummyTargetPos_ = emitterTransform.position + (emitterTransform.forward * 50.0f);

        Move();
    }

    /// <summary>
    /// 弾の寿命を設定する
    /// </summary>
    public async void Move()
    {
        var moveTime = 0.0f;

        // 5 秒間移動する
        while (!requestDestroy && moveTime < 5.0f && !Application.exitCancellationToken.IsCancellationRequested)
        {
            UpdatePos();

            moveTime += Time.deltaTime;
            await Task.Yield();
        }

        if (gameObject)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 弾の挙動を更新する
    /// </summary>
    public void UpdatePos()
    {
        var pos = (Vector3)matrix_.GetColumn(3);
        var targetPos = target_?.transform.position ?? dummyTargetPos_;

        // 今の位置からターゲット位置までの単位ベクトル
        var toTarget = (targetPos - pos).normalized;
        // 進行方向の単位ベクトル
        var dir = (Vector3)matrix_.GetColumn(2).normalized;
        // 現在の回転
        var rot = matrix_.rotation;

        // 進行方向とターゲットまでの向きの内積を計算する
        var cos = Vector3.Dot(toTarget, dir);

        // 角度差が一定以上ある場合は補正しない
        if (cos >= -0.5f)
        {
            var cross = Vector3.Cross(dir, toTarget);

            // 旋回角度を制限する
            var angle = Mathf.Min(Mathf.Acos(cos) * Mathf.Rad2Deg, 2.0f);

            // ターゲットまでの向きに補正する
            var q = Quaternion.AngleAxis(angle, cross);
            rot = q * rot;
        }

        // 加速度を反映する
        speed_ += accelerator_;

        // 向きと速度から座標を更新する
        pos += rot * (new Vector3(0, 0, 1) * speed_);

        matrix_.SetTRS(pos, rot, Vector3.one);

        transform.position = pos;
        transform.rotation = rot;
    }
}
