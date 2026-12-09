using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using Unity.VisualScripting;

public class CameraManager : SingleTon<CameraManager>, ISingleTon
{
    private const float _defaultOrthoSize = 10f;   // 基准正交大小
    [Header("-----主摄像机-----")]
    public Camera camera_Main;
    [Header("主摄像机位置")]
    public Transform tran_Camera;
    [Header("-----地下摄像机-----")]
    public Camera camera_UnderGround;
    [Header("地下摄像机位置")]
    public Transform tran_UnderGround;
    [Header("地下摄像机纹理")]
    public RenderTexture renderTexture_UnderGround;
    [Header("跟踪目标")]
    public Transform tran_Focus = null;
    [Header("跟踪速度")]
    public float float_moveSpeed;
    [Header("跟踪偏差")]
    public Vector3 vector3_offset;
    [HideInInspector]
    public Vector3 vector3_ref;
    [HideInInspector]
    public Vector3 vector3_targetPos;
    [HideInInspector]
    public Vector3 vector3_curPos;
    /// <summary>
    /// 当前屏幕宽度
    /// </summary>
    private int currentScreenWidth;
    /// <summary>
    /// 当前屏幕高度
    /// </summary>
    private int currentScreenHeight;

    public void Init()
    {
    }
    private void Update()
    {
        if (currentScreenWidth != Screen.width || currentScreenHeight != Screen.height)
        {
            currentScreenWidth = Screen.width;
            currentScreenHeight = Screen.height;
            UpdateScreen();
        }
    }
    private void LateUpdate()
    {
        FollowFocus();
    }
    #region//屏幕跟随
    public void SetFocus(Transform followTo,float zoom = 1)
    {
        tran_Focus = followTo;
        ZoomCamera(zoom, 0.5f);
    }
    public void SetFocus(Vector3 followTo, float zoom = 1)
    {
        vector3_targetPos = followTo;
        ZoomCamera(zoom, 0.5f);
    }
    public void SetFocusOffset()
    {

    }
    public void FollowFocus()
    {
        if (tran_Focus != null) vector3_targetPos = tran_Focus.position + vector3_offset;
        vector3_curPos = Vector3.SmoothDamp(transform.position, vector3_targetPos, ref vector3_ref, float_moveSpeed);
        transform.position = vector3_curPos;
    }
    #endregion
    #region//地下相机同步
    private void UpdateScreen()
    {
        UpdateRenderTexture(); // 屏幕变化时，重新创建RT
        SyncCameras();
    }
    /// <summary>
    /// 更新纹理尺寸                                                                                                                                                          
    /// </summary>
    void UpdateRenderTexture()
    {
        if (renderTexture_UnderGround != null)
        {
            // 释放原有的RT
            renderTexture_UnderGround.Release();
            // 创建新的RT，尺寸可以是屏幕的1/2或1/4以提高性能
            renderTexture_UnderGround.width = Mathf.Max(1, currentScreenWidth);
            renderTexture_UnderGround.height = Mathf.Max(1, currentScreenHeight);
        }
    }
    /// <summary>
    /// 同步相机
    /// </summary>
    void SyncCameras()
    {
        // 1. 同步视野 (FOV)
        // 这对于透视相机（Perspective）至关重要
        camera_UnderGround.fieldOfView = camera_Main.fieldOfView;

        // 2. 同步近/远裁剪平面
        camera_UnderGround.nearClipPlane = camera_Main.nearClipPlane;
        camera_UnderGround.farClipPlane = camera_Main.farClipPlane;

        // 3. 同步正交大小 (Orthographic Size)
        // 如果你的相机是正交模式（Orthographic），这个很重要
        camera_UnderGround.orthographic = camera_Main.orthographic;
        if (camera_UnderGround.orthographic)
        {
            camera_UnderGround.orthographicSize = camera_Main.orthographicSize;
        }

        // 4. 同步视口矩形 (Viewport Rect)
        // 确保渲染到屏幕的比例一致
        camera_UnderGround.rect = camera_Main.rect;

    }

    #endregion
    #region//屏幕效果
    /// <summary>
    /// 屏幕震动
    /// </summary>
    /// <param name="center"></param>
    /// <param name="maxDistance"></param>
    /// <param name="duration"></param>
    /// <param name="strength"></param>
    /// <param name="vibrato"></param>
    public void ShakeCamera(Vector2 center, float maxDistance, float duration, float strength, int vibrato)
    {
        float dist = Vector2.Distance(center, transform.position);

        if (dist >= maxDistance) return;
        float falloff = 1f - (dist / maxDistance);
        tran_Camera.DOKill();
        tran_Camera.localPosition = new Vector3(0, 0, -1);
        tran_Camera.DOShakePosition(duration, new Vector3(strength * falloff, strength * falloff, 0f), vibrato);
    }
    private Tween _zoomTween;
    /// <summary>
    /// 屏幕聚焦
    /// </summary>
    /// <param name="zoomVal"></param>
    /// <param name="duration"></param>
    /// <param name="minSize"></param>
    public void ZoomCamera(float zoomVal, float duration, float minSize = 2f)
    {
        if (camera_Main == null || camera_UnderGround == null) return;

        _zoomTween?.Kill();

        float mainTarget = Mathf.Max(_defaultOrthoSize * zoomVal, minSize);
        float underTarget = Mathf.Max(_defaultOrthoSize * zoomVal, minSize);

        _zoomTween = DOTween.Sequence()
            .Append(camera_Main.DOOrthoSize(mainTarget, duration).SetEase(Ease.OutQuad))
            .Join(camera_UnderGround.DOOrthoSize(underTarget, duration).SetEase(Ease.OutQuad));
    }
    #endregion
}
