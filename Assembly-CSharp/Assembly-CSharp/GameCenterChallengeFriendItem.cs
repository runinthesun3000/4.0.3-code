using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200027B RID: 635
public class GameCenterChallengeFriendItem : MonoBehaviour
{
	// Token: 0x1700029B RID: 667
	// (get) Token: 0x06001168 RID: 4456 RVA: 0x0006A600 File Offset: 0x00068800
	// (set) Token: 0x06001169 RID: 4457 RVA: 0x0006A608 File Offset: 0x00068808
	public bool Selected
	{
		get
		{
			return this._isSelected;
		}
		set
		{
			this._isSelected = value;
			if (this.selectedObj != null && this.defaultObj != null)
			{
				NGUITools.SetActive(this.selectedObj, this._isSelected);
				NGUITools.SetActive(this.defaultObj, !this._isSelected);
			}
			if (this._updateCallback != null)
			{
				this._updateCallback();
			}
		}
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x0600116A RID: 4458 RVA: 0x0006A67C File Offset: 0x0006887C
	public IUserProfile UserProfile
	{
		get
		{
			return this._friendProfile;
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0006A684 File Offset: 0x00068884
	public void Initialize(IUserProfile profile, global::EB.Action callback)
	{
		this._updateCallback = callback;
		this._friendProfile = profile;
		if (this._friendProfile != null)
		{
			global::EB.Debug.Log("Initialize friend item", new object[0]);
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
			component.mainTexture = this._friendProfile.image;
			if (component.mainTexture == null)
			{
				global::EB.Debug.Log("texture is null for " + this._friendProfile.userName, new object[0]);
			}
			this.selectedObj = Util.GetObjectExactMatch(base.gameObject, "Selected");
			this.defaultObj = Util.GetObjectExactMatch(base.gameObject, "Default");
			UIUtils.SetLabelContents(this.selectedObj, "LabelName", this._friendProfile.userName);
			UIUtils.SetLabelContents(this.defaultObj, "LabelName", this._friendProfile.userName);
			this.Selected = false;
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0006A77C File Offset: 0x0006897C
	private void OnClick()
	{
		this.Selected = !this.Selected;
	}

	// Token: 0x0400116F RID: 4463
	private IUserProfile _friendProfile;

	// Token: 0x04001170 RID: 4464
	private bool _isSelected;

	// Token: 0x04001171 RID: 4465
	private GameObject selectedObj;

	// Token: 0x04001172 RID: 4466
	private GameObject defaultObj;

	// Token: 0x04001173 RID: 4467
	private global::EB.Action _updateCallback;
}
