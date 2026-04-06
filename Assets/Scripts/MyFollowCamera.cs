using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyFollowCamera : MonoBehaviour
{
    [SerializeField] private GameObject _NRCameraRig;
    [SerializeField] private GameObject _targetObject;

    private void Update()
    {
        if (_NRCameraRig == null || _targetObject == null)
        {
            Debug.LogError("Nreal Camera Rig or target object is not assigned.");
            return;
        }

        // Nrealデバイスの座標系に基づいて位置を取得
        Vector3 targetPosition = _NRCameraRig.transform.position + _NRCameraRig.transform.forward;

        // 追従したいオブジェクトとNrealデバイスの距離を保持
        float distance = Vector3.Distance(_targetObject.transform.position, _NRCameraRig.transform.position);

        // Nrealデバイスの回転を考慮
        Quaternion targetRotation = _NRCameraRig.transform.rotation;

        // カメラ位置と回転を徐々に移動・回転
        transform.position = _NRCameraRig.transform.position + _NRCameraRig.transform.forward * distance;
        transform.rotation = targetRotation;
    }
}