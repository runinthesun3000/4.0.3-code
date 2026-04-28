using System;
using EB;
using UnityEngine;

// Token: 0x02000327 RID: 807
public class ScrollListItemPerformanceUpgrade : ScrollListItem
{
	// Token: 0x0600183F RID: 6207 RVA: 0x000A5C34 File Offset: 0x000A3E34
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UISprite>(objectExactMatch2);
		this._fullyUpgradedIcon = Util.GetObjectExactMatch(base.gameObject, "FullyUpgradedIcon");
		this._canUpgradeArrow = Util.GetObjectExactMatch(base.gameObject, "UpgradeArrow");
		NGUITools.SetActive(this._canUpgradeArrow, false);
		this._clockIcon = Util.GetObjectExactMatch(base.gameObject, "ClockIcon");
		NGUITools.SetActive(this._clockIcon, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this._glowAnim = Util.FindComponent<AnimatedAlpha>(this._glow);
		NGUITools.SetActive(this._fullyUpgradedIcon, false);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06001840 RID: 6208 RVA: 0x000A5D34 File Offset: 0x000A3F34
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06001841 RID: 6209 RVA: 0x000A5D78 File Offset: 0x000A3F78
	public CarDB.ENGINE_UPGRADE_CATEGORY EngineUpgradeCategory
	{
		get
		{
			return this._engineUpgradeCategory;
		}
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000A5D80 File Offset: 0x000A3F80
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName)
	{
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._engineUpgradeCategory = engineUpgradeCategory;
		this._iconTexture.spriteName = textureName;
		this._iconTexture.MakePixelPerfect();
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000A5DD4 File Offset: 0x000A3FD4
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._engineUpgradeCategory);
		this.ToggleItemSelected(true);
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000A5E00 File Offset: 0x000A4000
	public override void ToggleItemSelected(bool selected)
	{
		this._bgTexture.spriteName = ((!selected) ? "Customize_Tray_Button" : "Customize_Tray_Button_Selected");
		base.ToggleItemSelected(selected);
		if (this._glowAnim != null)
		{
			UITexture component = this._glow.GetComponent<UITexture>();
			if (selected)
			{
				this._glowAnim.enabled = false;
				if (component != null)
				{
					component.alpha = 1f;
				}
			}
			else
			{
				this._glowAnim.enabled = true;
			}
		}
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x000A5E8C File Offset: 0x000A408C
	public void ToggleFullyUpgradeIcon(bool enable)
	{
		if (this._fullyUpgradedIcon != null)
		{
			NGUITools.SetActive(this._fullyUpgradedIcon, enable);
		}
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x000A5EAC File Offset: 0x000A40AC
	public void ToggleClockIcon(bool enable)
	{
		if (this._clockIcon != null)
		{
			NGUITools.SetActive(this._clockIcon, enable);
		}
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x000A5ECC File Offset: 0x000A40CC
	public void ToggleCanUpgradeIconAndGlow(bool enable)
	{
		if (this._glow != null)
		{
			UITexture component = this._glow.GetComponent<UITexture>();
			if (component != null)
			{
				component.color = ((!enable) ? this.NORMAL_GLOW : this.CAN_UPGRADE_GLOW);
			}
			NGUITools.SetActive(this._glow, false);
		}
		if (this._canUpgradeArrow != null)
		{
			NGUITools.SetActive(this._canUpgradeArrow, enable);
		}
	}

	// Token: 0x040018F0 RID: 6384
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x040018F1 RID: 6385
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x040018F2 RID: 6386
	public Color NORMAL_GLOW;

	// Token: 0x040018F3 RID: 6387
	public Color CAN_UPGRADE_GLOW;

	// Token: 0x040018F4 RID: 6388
	public Color CAN_UPGRADE_TINT;

	// Token: 0x040018F5 RID: 6389
	private UILabel _labelMessage;

	// Token: 0x040018F6 RID: 6390
	private UISprite _iconTexture;

	// Token: 0x040018F7 RID: 6391
	private UISlicedSprite _bgTexture;

	// Token: 0x040018F8 RID: 6392
	private GameObject _fullyUpgradedIcon;

	// Token: 0x040018F9 RID: 6393
	private GameObject _canUpgradeArrow;

	// Token: 0x040018FA RID: 6394
	private GameObject _clockIcon;

	// Token: 0x040018FB RID: 6395
	private GameObject _callbackGameObject;

	// Token: 0x040018FC RID: 6396
	private string _callbackFunctionName;

	// Token: 0x040018FD RID: 6397
	private CarDB.ENGINE_UPGRADE_CATEGORY _engineUpgradeCategory;

	// Token: 0x040018FE RID: 6398
	private AnimatedAlpha _glowAnim;
}
