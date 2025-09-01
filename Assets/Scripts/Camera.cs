using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    /// <summary>
    /// 弾のプレハブ
    /// </summary>
    [SerializeField]
    private PlayerManager player_ = null;


    /// <summary>
    /// カメラのローカル行列
    /// </summary>
    private Matrix4x4 localMatrix_ = Matrix4x4.identity;

    /// <summary>
    /// 初期化
    /// </summary>
    private void Start()
    {
        Vector3 offset = new Vector3(0.3f, 0.3f, -2.5f);
        localMatrix_.SetTRS(offset, Quaternion.identity, Vector3.one);
    }

    /// <summary>
    /// カメラ位置を更新する
    /// </summary>
    private void LateUpdate()
    {
        Matrix4x4 mat = player_.worldMatrix * localMatrix_;

        transform.position = mat.GetColumn(3);
        transform.rotation = mat.rotation;
    }

}
