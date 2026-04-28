using System;
using UnityEngine;

// Token: 0x020001DC RID: 476
[RequireComponent(typeof(UISprite))]
[AddComponentMenu("NGUI/Examples/UI Cursor")]
public class UICursor : MonoBehaviour
{
	// Token: 0x06000E8D RID: 3725 RVA: 0x0003CD2C File Offset: 0x0003AF2C
	private void Awake()
	{
		UICursor.mInstance = this;
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0003CD34 File Offset: 0x0003AF34
	private void OnDestroy()
	{
		UICursor.mInstance = null;
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0003CD3C File Offset: 0x0003AF3C
	private void Start()
	{
		this.mTrans = base.transform;
		this.mSprite = base.GetComponentInChildren<UISprite>();
		this.mAtlas = this.mSprite.atlas;
		this.mSpriteName = this.mSprite.spriteName;
		this.mSprite.depth = 100;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x0003CDB8 File Offset: 0x0003AFB8
	private void Update()
	{
		if (this.mSprite.atlas != null)
		{
			Vector3 mousePosition = Input.mousePosition;
			if (this.uiCamera != null)
			{
				mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
				mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(mousePosition);
				if (this.uiCamera.isOrthoGraphic)
				{
					this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(this.mTrans.localPosition, this.mTrans.localScale);
				}
			}
			else
			{
				mousePosition.x -= (float)Screen.width * 0.5f;
				mousePosition.y -= (float)Screen.height * 0.5f;
				this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(mousePosition, this.mTrans.localScale);
			}
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0003CEC8 File Offset: 0x0003B0C8
	public static void Clear()
	{
		UICursor.Set(UICursor.mInstance.mAtlas, UICursor.mInstance.mSpriteName);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0003CEE4 File Offset: 0x0003B0E4
	public static void Set(UIAtlas atlas, string sprite)
	{
		if (UICursor.mInstance != null)
		{
			UICursor.mInstance.mSprite.atlas = atlas;
			UICursor.mInstance.mSprite.spriteName = sprite;
			UICursor.mInstance.mSprite.MakePixelPerfect();
			UICursor.mInstance.Update();
		}
	}

	// Token: 0x040007F1 RID: 2033
	private static UICursor mInstance;

	// Token: 0x040007F2 RID: 2034
	public Camera uiCamera;

	// Token: 0x040007F3 RID: 2035
	private Transform mTrans;

	// Token: 0x040007F4 RID: 2036
	private UISprite mSprite;

	// Token: 0x040007F5 RID: 2037
	private UIAtlas mAtlas;

	// Token: 0x040007F6 RID: 2038
	private string mSpriteName;
}
