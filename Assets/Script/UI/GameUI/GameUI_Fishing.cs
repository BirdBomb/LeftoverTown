using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI_Fishing : MonoBehaviour
{
    public Transform tran_HookRoot;
    public SpriteRenderer spriteRenderer_Hook;
    public SpriteRenderer spriteRenderer_BG;
    public SpriteRenderer spriteRenderer_Item;
    public TextMeshProUGUI text_AreaInfo;
    public Text text_TimeInfo;
    private Vector3 vector3_OffsetX = new Vector3(2f, 0, 0);
    private Vector3 vector3_OffsetY = new Vector3(0, 1f, 0);
    private float float_RotAngle = 3;
    private void ResetPanel()
    {
        spriteRenderer_Item.color = new Color(0, 0, 0, 0);
        spriteRenderer_Hook.DOKill();
        spriteRenderer_Hook.transform.DOKill();
        spriteRenderer_Hook.transform.localPosition = Vector3.zero;
        tran_HookRoot.DOKill();
        tran_HookRoot.DOLocalMoveY(5, 0.5f).SetEase(Ease.InBack);
        tran_HookRoot.DOLocalRotate(new Vector3(0, 0, -float_RotAngle), 0.5f).OnComplete(() =>
        {
            tran_HookRoot.DOLocalRotate(new Vector3(0, 0, float_RotAngle), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        });
    }
    public void ShowPanel(Vector3 fishingPoint,Vector3 playerPos)
    {
        ResetPanel();
        if (fishingPoint.x >= playerPos.x)
        {
            transform.position = playerPos - vector3_OffsetX + vector3_OffsetY;
        }
        else
        {
            transform.position = playerPos + vector3_OffsetX + vector3_OffsetY;
        }
        transform.DOKill();
        transform.localScale = new Vector3(1, 0, 1);
        transform.DOScale(Vector3.one, 0.18f).SetEase(Ease.OutBack);
    }
    public void HidePanel()
    {

    }
    public void ShowItem(Sprite item)
    {
        tran_HookRoot.DOKill();
        tran_HookRoot.localEulerAngles = new Vector3(0, 0, 0);
        spriteRenderer_Item.sprite = item;
        spriteRenderer_Item.DOFade(0.5f, 0.5f);
        spriteRenderer_Item.transform.DOShakePosition(10, 0.1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        spriteRenderer_Hook.transform.DOShakePosition(10, 0.1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
    }
    public void HideItem()
    {
        tran_HookRoot.DOKill();
        spriteRenderer_Item.transform.DOKill();
        spriteRenderer_Hook.transform.DOKill();
        spriteRenderer_Item.DOFade(0f, 0.2f);
        spriteRenderer_Item.transform.localPosition = Vector3.zero;
        spriteRenderer_Hook.transform.localPosition = Vector3.zero;
        tran_HookRoot.DOLocalRotate(new Vector3(0, 0, -float_RotAngle), 0.5f).OnComplete(() =>
        {
            tran_HookRoot.DOLocalRotate(new Vector3(0, 0, float_RotAngle), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        });
    }
    public void MoveHook(bool deep,int time)
    {
        tran_HookRoot.DOKill();
        text_AreaInfo.text = deep ? "深水区" : "浅水区";
        text_TimeInfo.text = time.ToString();
        if (deep) tran_HookRoot.DOLocalMoveY(3, 1f).SetEase(Ease.InOutBack);
        else tran_HookRoot.DOLocalMoveY(5, 1f).SetEase(Ease.InOutBack);
        tran_HookRoot.DOLocalRotate(new Vector3(0, 0, -float_RotAngle), 0.5f).OnComplete(() =>
        {
            tran_HookRoot.DOLocalRotate(new Vector3(0, 0, float_RotAngle), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        });
    }
    public void Reaping()
    {
        tran_HookRoot.DOKill();
        tran_HookRoot.DOLocalMoveY(8,0.5f).SetEase(Ease.InOutBack);
    }
}
