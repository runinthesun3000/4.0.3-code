using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000256 RID: 598
public class CarPurchasedUI : PopupScript
{
	// Token: 0x06000FEC RID: 4076 RVA: 0x0005FAAC File Offset: 0x0005DCAC
	protected override void OnStart()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		this._frameCount = global::UnityEngine.Time.frameCount;
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x0005FB00 File Offset: 0x0005DD00
	public void SetParamsPinkSlip(CarDB.CarMetaData carMetaData, string title, string sub, string desc, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		if (carMetaData != null)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", desc);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", sub);
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._callback = callback;
		}
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x0005FB88 File Offset: 0x0005DD88
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_PURCHASE_CONFIRM_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x0005FC28 File Offset: 0x0005DE28
	protected override void OnUpdate()
	{
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005FC2C File Offset: 0x0005DE2C
	private void OnYes(GameObject caller)
	{
		if (global::UnityEngine.Time.frameCount > this._frameCount + 2)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
			base.ClosePopup();
		}
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x0005FC6C File Offset: 0x0005DE6C
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x0005FD54 File Offset: 0x0005DF54
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0005FD68 File Offset: 0x0005DF68
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001007 RID: 4103
	private string _curTexturePath;

	// Token: 0x04001008 RID: 4104
	private int _frameCount;
}
