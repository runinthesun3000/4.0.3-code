using System;
using EB;
using UnityEngine;

// Token: 0x020002A2 RID: 674
public class ClassUnlockCarItem : MonoBehaviour
{
	// Token: 0x06001347 RID: 4935 RVA: 0x0007A368 File Offset: 0x00078568
	private void Awake()
	{
		this._thumbnailTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "frameRegular");
		if (objectExactMatch != null)
		{
			this._bgSprite = objectExactMatch.GetComponent<UISprite>();
			if (this._bgSprite != null)
			{
				this._originalColor = this._bgSprite.color;
			}
		}
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x0007A3DC File Offset: 0x000785DC
	public void Init(CarDB.CarMetaData metaData)
	{
		this.UpdateCarThumbnail(metaData);
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x0007A3E8 File Offset: 0x000785E8
	private void UpdateCarThumbnail(CarDB.CarMetaData metaData)
	{
		this._curTexturePath = "ui_thumbnails/" + metaData.name;
		TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x0007A420 File Offset: 0x00078620
	public void OnTextureLoaded(Texture2D texture)
	{
		if (texture == null)
		{
			global::EB.Debug.LogWarning("failed to load thumbnail: " + this._curTexturePath, new object[0]);
			return;
		}
		this._thumbnailTexture.mainTexture = texture;
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x0007A464 File Offset: 0x00078664
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x0007A478 File Offset: 0x00078678
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x0400132C RID: 4908
	private MyCarsUI parent;

	// Token: 0x0400132D RID: 4909
	private UITexture _thumbnailTexture;

	// Token: 0x0400132E RID: 4910
	private string _curTexturePath;

	// Token: 0x0400132F RID: 4911
	private UISprite _bgSprite;

	// Token: 0x04001330 RID: 4912
	private Color _originalColor;
}
