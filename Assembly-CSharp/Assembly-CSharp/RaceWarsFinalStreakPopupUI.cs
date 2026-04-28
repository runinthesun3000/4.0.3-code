using System;
using EB;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class RaceWarsFinalStreakPopupUI : PopupScript
{
	// Token: 0x060014C6 RID: 5318 RVA: 0x00088378 File Offset: 0x00086578
	private void Awake()
	{
		base.OnAwake();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Texture"));
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x0008839C File Offset: 0x0008659C
	private void Start()
	{
		base.OnStart();
		string text = "ui_portraits/story_actorpopup_small_elite_car";
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTextureLoaded));
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x000883D0 File Offset: 0x000865D0
	private void OnContinueClicked()
	{
		base.OnClose();
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x000883D8 File Offset: 0x000865D8
	private void OnEliteBadgeTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._eliteBadgeTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0400149A RID: 5274
	private UITexture _eliteBadgeTexture;
}
