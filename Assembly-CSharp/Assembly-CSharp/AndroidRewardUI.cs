using System;
using EB;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000247 RID: 583
public class AndroidRewardUI : MonoBehaviour
{
	// Token: 0x06000F77 RID: 3959 RVA: 0x0005D80C File Offset: 0x0005BA0C
	private void Start()
	{
		Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>().text = "ID_UI_ANDROID_REWARD";
		Util.GetObjectExactMatch(base.gameObject, "VinylLabel").GetComponent<UILabel>().text = "ID_UI_SUMMER_VINYL";
		this._vinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/android_summer", this, new global::EB.Action<Texture2D>(this.OnVinyl));
		this.Reward();
	}

	// Token: 0x06000F78 RID: 3960 RVA: 0x0005D894 File Offset: 0x0005BA94
	private void Reward()
	{
		if (!UnlocksManager.Instance.IsUnlocked("summervinyl"))
		{
			UnlocksManager.Instance.Unlock("summervinyl");
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-172002896));
			Profile.Instance.Save();
		}
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x0005D8F0 File Offset: 0x0005BAF0
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup("AndroidRewardUI");
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x0005D924 File Offset: 0x0005BB24
	private void OnVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._vinylTexture.mainTexture = texture;
			this._vinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x0005D94C File Offset: 0x0005BB4C
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x0005D954 File Offset: 0x0005BB54
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/android_summer");
	}

	// Token: 0x04000FA7 RID: 4007
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x04000FA8 RID: 4008
	private UITexture _vinylTexture;
}
