using System;
using EB;
using UnityEngine;

// Token: 0x0200032A RID: 810
public class ScrollListItemVisualUpgrade : ScrollListItem
{
	// Token: 0x06001859 RID: 6233 RVA: 0x000A65F4 File Offset: 0x000A47F4
	protected override void Awake()
	{
		base.Awake();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelMessage");
		this._labelMessage = Util.FindComponent<UILabel>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch2);
		this._shadowObj = Util.GetObjectExactMatch(base.gameObject, "Shadow");
		this._shadowTexture = Util.FindComponent<UITexture>(this._shadowObj);
		NGUITools.SetActive(this._shadowObj, false);
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "panelInnerBg");
		this._bgTexture = Util.FindComponent<UISlicedSprite>(objectExactMatch3);
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "Owned");
		this._saleGameObj = Util.GetObjectExactMatch(base.gameObject, "Sale");
		this.ToggleOwned(false);
		this.ToggleForSale(false);
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.ShowTextureOnClick = true;
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x0600185A RID: 6234 RVA: 0x000A6718 File Offset: 0x000A4918
	public CarDB.VISUAL_UPGRADE_CATEGORY VisualUpgradeCategory
	{
		get
		{
			return this._vuCategory;
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x0600185B RID: 6235 RVA: 0x000A6720 File Offset: 0x000A4920
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x0600185C RID: 6236 RVA: 0x000A6728 File Offset: 0x000A4928
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._bgTexture.transform.localScale.x, this._bgTexture.transform.localScale.y);
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x0600185D RID: 6237 RVA: 0x000A676C File Offset: 0x000A496C
	// (set) Token: 0x0600185E RID: 6238 RVA: 0x000A6774 File Offset: 0x000A4974
	public bool MoveTextureUpOnSelection
	{
		get
		{
			return this._moveTextureUpOnSelection;
		}
		set
		{
			this._moveTextureUpOnSelection = value;
		}
	}

	// Token: 0x170002DF RID: 735
	// (set) Token: 0x0600185F RID: 6239 RVA: 0x000A6780 File Offset: 0x000A4980
	public bool ShowShadow
	{
		set
		{
			if (this._shadowObj != null)
			{
				NGUITools.SetActive(this._shadowObj, value);
			}
		}
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x000A67A0 File Offset: 0x000A49A0
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		UIUtils.ResizeLabelForText(this._labelMessage);
		this._iconTexture.MakePixelPerfect();
		this._vuCategory = visualUpgradeCategory;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this.LoadTexture();
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x000A6800 File Offset: 0x000A4A00
	public void SetParameters(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + spriteName;
		this._labelMessage.text = label;
		this._iconTexture.MakePixelPerfect();
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callBackFunctionName;
		this._vuMetaData = metaData;
		this._vuCategory = metaData.VisualUpgradeCategory;
		this.LoadTexture();
		bool flag = this._vuMetaData.visualUpgradeSoftCurrencySale > 0f || this._vuMetaData.visualUpgradeHardCurrencySale > 0f;
		this.ToggleForSale(flag);
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000A6894 File Offset: 0x000A4A94
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		TexturePoolManager.Instance.LoadTexture("ui_visualupgrade/spheres_shadow", this, new global::EB.Action<Texture2D>(this.OnShadowLoaded));
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x000A68DC File Offset: 0x000A4ADC
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x000A68F0 File Offset: 0x000A4AF0
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
			this._iconTexture.GetComponent<TextureFade>().SetTexture(this._iconTexture);
		}
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x000A6938 File Offset: 0x000A4B38
	private void OnShadowLoaded(Texture2D texture)
	{
		if (texture != null && this._shadowTexture != null)
		{
			this._shadowTexture.mainTexture = texture;
			this._shadowTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x000A697C File Offset: 0x000A4B7C
	public override void OnScrollItemClicked()
	{
		base.OnScrollItemClicked();
		this.ToggleItemSelected(true);
		if (this._vuMetaData != null)
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
		}
		else
		{
			this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuCategory);
		}
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x000A69DC File Offset: 0x000A4BDC
	public override void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._bgTexture.spriteName = "Customize_Tray_Button_Selected";
			if (this._moveTextureUpOnSelection)
			{
				this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
			}
		}
		else
		{
			this._bgTexture.spriteName = "Customize_Tray_Button";
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
		base.ToggleItemSelected(selected);
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x000A6A78 File Offset: 0x000A4C78
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x000A6A88 File Offset: 0x000A4C88
	public void ToggleForSale(bool visible)
	{
		NGUITools.SetActive(this._saleGameObj, visible);
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x000A6A98 File Offset: 0x000A4C98
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x000A6AA8 File Offset: 0x000A4CA8
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0400191C RID: 6428
	private const string BG_TEXTURE_NAME_ENABLED = "Customize_Tray_Button_Selected";

	// Token: 0x0400191D RID: 6429
	private const string BG_TEXTURE_NAME_DISABLED = "Customize_Tray_Button";

	// Token: 0x0400191E RID: 6430
	private UILabel _labelMessage;

	// Token: 0x0400191F RID: 6431
	private UITexture _iconTexture;

	// Token: 0x04001920 RID: 6432
	private UISlicedSprite _bgTexture;

	// Token: 0x04001921 RID: 6433
	private GameObject _ownedGameObj;

	// Token: 0x04001922 RID: 6434
	private GameObject _saleGameObj;

	// Token: 0x04001923 RID: 6435
	private GameObject _callbackGameObject;

	// Token: 0x04001924 RID: 6436
	private string _callbackFunctionName;

	// Token: 0x04001925 RID: 6437
	private CarDB.VISUAL_UPGRADE_CATEGORY _vuCategory;

	// Token: 0x04001926 RID: 6438
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x04001927 RID: 6439
	private BoxCollider _boxCollider;

	// Token: 0x04001928 RID: 6440
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x04001929 RID: 6441
	private string _texutrePath;

	// Token: 0x0400192A RID: 6442
	private bool _moveTextureUpOnSelection;

	// Token: 0x0400192B RID: 6443
	private GameObject _shadowObj;

	// Token: 0x0400192C RID: 6444
	private UITexture _shadowTexture;

	// Token: 0x0400192D RID: 6445
	private bool _showShadow;
}
