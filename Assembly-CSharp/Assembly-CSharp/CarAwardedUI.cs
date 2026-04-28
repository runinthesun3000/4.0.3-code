using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000255 RID: 597
public class CarAwardedUI : PopupScript
{
	// Token: 0x06000FE5 RID: 4069 RVA: 0x0005F87C File Offset: 0x0005DA7C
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

	// Token: 0x06000FE6 RID: 4070 RVA: 0x0005F8D0 File Offset: 0x0005DAD0
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_CAR_REWARD_DELIVERY_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_CAR_REWARD_DELIVERY_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x0005F970 File Offset: 0x0005DB70
	private void OnYes(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnCarAwardedUIYes", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x0005F9A0 File Offset: 0x0005DBA0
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

	// Token: 0x06000FE9 RID: 4073 RVA: 0x0005FA88 File Offset: 0x0005DC88
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x0005FA9C File Offset: 0x0005DC9C
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001005 RID: 4101
	private string _curTexturePath;

	// Token: 0x04001006 RID: 4102
	private int _frameCount;
}
