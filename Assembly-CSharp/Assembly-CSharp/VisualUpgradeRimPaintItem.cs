using System;
using EB;
using UnityEngine;

// Token: 0x020002FD RID: 765
public class VisualUpgradeRimPaintItem : MonoBehaviour
{
	// Token: 0x06001744 RID: 5956 RVA: 0x000A0314 File Offset: 0x0009E514
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch);
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "OwnedIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Container");
		objectExactMatch2.transform.localScale = new Vector3(-objectExactMatch2.transform.localScale.x, objectExactMatch2.transform.localScale.y, objectExactMatch2.transform.localScale.z);
		this.ToggleOwned(false);
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06001745 RID: 5957 RVA: 0x000A03E0 File Offset: 0x0009E5E0
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x000A03E8 File Offset: 0x0009E5E8
	public void SetParameters(GameObject callbackGameObject, string callbackFunctionName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + metaData.visualUpgradeUIIconName;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callbackFunctionName;
		this._vuMetaData = metaData;
		this.LoadTexture();
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x000A041C File Offset: 0x0009E61C
	public void SelectItemWithNoCallback()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x000A0454 File Offset: 0x0009E654
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x000A04A0 File Offset: 0x0009E6A0
	public void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
		}
		else
		{
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x000A050C File Offset: 0x0009E70C
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x000A051C File Offset: 0x0009E71C
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x000A052C File Offset: 0x0009E72C
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x000A054C File Offset: 0x0009E74C
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x000A0560 File Offset: 0x0009E760
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x000A0588 File Offset: 0x0009E788
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x040017BF RID: 6079
	private UITexture _iconTexture;

	// Token: 0x040017C0 RID: 6080
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x040017C1 RID: 6081
	private string _callbackFunctionName;

	// Token: 0x040017C2 RID: 6082
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x040017C3 RID: 6083
	private BoxCollider _boxCollider;

	// Token: 0x040017C4 RID: 6084
	private GameObject _callbackGameObject;

	// Token: 0x040017C5 RID: 6085
	private GameObject _ownedGameObj;

	// Token: 0x040017C6 RID: 6086
	private string _texutrePath;
}
