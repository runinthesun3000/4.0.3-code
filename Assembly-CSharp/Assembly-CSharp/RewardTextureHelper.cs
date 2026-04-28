using System;
using EB;
using UnityEngine;

// Token: 0x020002D2 RID: 722
public class RewardTextureHelper : MonoBehaviour
{
	// Token: 0x06001546 RID: 5446 RVA: 0x0008C034 File Offset: 0x0008A234
	private void Awake()
	{
		this._rewardTexture = Util.FindComponent<UITexture>(base.gameObject);
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x0008C048 File Offset: 0x0008A248
	public void LoadTexture(string textureName)
	{
		this._texturePath = textureName;
		TexturePoolManager.Instance.LoadTexture(this._texturePath, this, new global::EB.Action<Texture2D>(this.OnRewardTextureLoaded));
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x0008C07C File Offset: 0x0008A27C
	private void OnRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._rewardTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0008C098 File Offset: 0x0008A298
	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._texturePath))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._texturePath);
		}
	}

	// Token: 0x04001539 RID: 5433
	private UITexture _rewardTexture;

	// Token: 0x0400153A RID: 5434
	private string _texturePath;
}
