using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    /// <summary>
    /// 初期座標
    /// </summary>
    private Vector3 initPosition_ = Vector3.zero;

    /// <summary>
    /// 浮遊移動計算
    /// </summary>
    private Vector3 floating_ = Vector3.zero;

    /// <summary>
    /// 浮遊移動の長さ
    /// </summary>
    private Vector3 floatingLength_ = Vector3.one;

    /// <summary>
    /// 浮遊移動の間隔
    /// </summary>
    private Vector3 floatingInterval_ = Vector3.one;

    /// <summary>
    /// 
    /// </summary>
    private Vector3 shakeVector_ = Vector3.zero;

    /// <summary>
    /// 
    /// </summary>
    private bool damage_ = false;


    /// <summary>
    /// 更新処理
    /// </summary>
    private void Update()
    {
        floating_.x = Mathf.Sin(Time.time * floatingInterval_.x) * floatingLength_.x;
        floating_.z = Mathf.Sin(Time.time * floatingInterval_.y) * floatingLength_.z;
        floating_.y = Mathf.Cos(Time.time * floatingInterval_.z) * floatingLength_.y;
    }

    /// <summary>
    /// 初期座標を設定する
    /// </summary>
    /// <param name="pos">初期座標</param>
    public void initializePosition(Vector3 pos)
    {
        initPosition_ = pos;
        transform.position = initPosition_;

        floatingLength_.x = Random.Range(0.1f, 0.3f);
        floatingLength_.y = Random.Range(0.3f, 1.0f);
        floatingLength_.z = Random.Range(0.1f, 0.3f);

        floatingInterval_.x = Random.Range(0.5f, 2.0f);
        floatingInterval_.y = Random.Range(1.0f, 3.0f);
        floatingInterval_.z = Random.Range(0.5f, 2.0f);
    }

    /// <summary>
    /// ターゲットとして設定する
    /// </summary>
    /// <param name="enable">true:設定する / false:解除する</param>
    public void SetTarget(bool enable)
    {
        if (damage_)
        {
            return;
        }

        // マテリアルの色を変更する
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.materials[0].color = enable ? Color.red : Color.white;
    }


    /// <summary>
    /// 
    /// </summary>
    private async void Shake()
    {
        var moveTime = 0.0f;

        var count = 0;
        const int shakeInterval = 2;

        Vector3 prevVec = Vector3.zero;
        Vector3 nextVec = Vector3.zero;

        while (moveTime < 0.5f && !Application.exitCancellationToken.IsCancellationRequested)
        {
            if (count == 0)
            {
                prevVec = nextVec;
                nextVec = new Vector3(Random.Range(-0.15f, 0.15f), Random.Range(-0.15f, 0.15f), Random.Range(-0.15f, 0.15f));
            }

            shakeVector_ = Vector3.Lerp(prevVec, nextVec, (float)count / shakeInterval);
            count = (count + 1) % shakeInterval;

            moveTime += Time.deltaTime;
            await Task.Yield();
        }

        shakeVector_ = Vector3.zero;
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.materials[0].color = Color.white;

        damage_ = false;
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    private void LateUpdate()
    {
        transform.position = (initPosition_ + floating_) + shakeVector_;
    }


    /// <summary>
    /// 
    /// </summary>
    public void Damage()
    {
        if (damage_)
        {
            return;
        }

        damage_ = true;

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.materials[0].color = Color.yellow;

        Shake();
    }


}
