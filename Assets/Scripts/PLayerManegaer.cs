using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager: MonoBehaviour
{
    /// <summary>
    /// 視野角(角度) 
    /// </summary>
    [SerializeField]
    private float viewAngle_ = 30.0f;

    /// <summary>
    /// ターゲット候補
    /// </summary>
    [SerializeField]
    private TargetCandidates targetCandidates_ = null;

    /// <summary>
    /// 弾のエミッタ
    /// </summary>
    [SerializeField]
    private BulletEmitter bulletEmitter_ = null;

    /// <summary>
    /// 弾リスト
    /// </summary>
    public List<BulletManager> bullets => bulletEmitter_.bullets;

    /// <summary>
    /// 視野角(ラジアン)
    /// </summary>
    public float viewRadian => viewAngle_ * Mathf.Deg2Rad;

    /// <summary>
    /// プレイヤーのワールド行列を取得
    /// </summary>
    public Matrix4x4 worldMatrix => worldMatrix_;

    /// <summary>
    /// プレイヤーのワールド行列 
    /// </summary>
    private Matrix4x4 worldMatrix_ = new Matrix4x4();

    /// <summary>
    /// 開始処理
    /// </summary>
    void Start()
    {
        // 単位行列に初期化する
        worldMatrix_.SetTRS(new Vector3(0, 10, 0), Quaternion.identity, Vector3.one);
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    void Update()
    {
        // 回転
        const float moveAngle = 0.5f;
        float yaw = 0.0f, pitch = 0.0f;
        if (Input.GetKey(KeyCode.UpArrow))
        {
            pitch = -moveAngle;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            pitch = moveAngle;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            yaw = moveAngle;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            yaw = -moveAngle;
        }

        // 平行移動
        const float moveSpeed = 0.2f;
        Vector4 vec = new Vector3();
        if (Input.GetKey(KeyCode.W))
        {
            vec.z = moveSpeed;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            vec.z = -moveSpeed;
        }

        // 回転行列を正しく反映させるために原点に戻す
        var prevPos = worldMatrix_.GetColumn(3);
        worldMatrix_.SetColumn(3, Vector4.zero);

        // 回転行列
        Matrix4x4 pitchMatrix = Matrix4x4.Rotate(Quaternion.Euler(pitch, 0, 0));
        Matrix4x4 yawMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, yaw, 0));

        // ワールド行列に現在のフレームの行列を掛け合わせて更新する
        worldMatrix_ = yawMatrix * worldMatrix_ * pitchMatrix;
        vec = worldMatrix_ * vec;
        worldMatrix_.SetColumn(3, prevPos + vec);

        // ワールド行列から座標、回転、拡大縮小を取得して設定する
        transform.position = worldMatrix_.GetColumn(3);
        transform.rotation = worldMatrix_.rotation;
        transform.localScale = worldMatrix_.lossyScale;

        // ターゲットを更新する
        if (Input.GetKey(KeyCode.Z))
        {
            targetCandidates_?.UpdateTarget();
        }
        else if (Input.GetKeyUp(KeyCode.Z))
        {
            bulletEmitter_.Emit(worldMatrix_, targetCandidates_);
            targetCandidates_?.ClearTarget();
        }
    }
}
