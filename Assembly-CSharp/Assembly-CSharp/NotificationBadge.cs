using System;
using EB;
using UnityEngine;

// Token: 0x0200031F RID: 799
public class NotificationBadge : MonoBehaviour
{
	// Token: 0x06001800 RID: 6144 RVA: 0x000A4C7C File Offset: 0x000A2E7C
	private void Awake()
	{
		this._badgeIcon = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Badge_Icon"));
		this._badgeLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Badge_Label"));
		TexturePoolManager.Instance.LoadTexture(this._badgeIconTexture, this, new global::EB.Action<Texture2D>(this.OnBadgeTextureLoaded));
		this.SetNotificationsLabel();
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06001801 RID: 6145 RVA: 0x000A4CE4 File Offset: 0x000A2EE4
	// (set) Token: 0x06001802 RID: 6146 RVA: 0x000A4CEC File Offset: 0x000A2EEC
	public int Notifications
	{
		get
		{
			return this._notifications;
		}
		set
		{
			this._notifications = value;
			this.SetNotificationsLabel();
		}
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x000A4CFC File Offset: 0x000A2EFC
	public void SetNotificationsLabel()
	{
		if (this._badgeIcon == null || this._badgeLabel == null)
		{
			return;
		}
		if (this._notifications <= 0)
		{
			this._badgeIcon.alpha = 0f;
			this._badgeLabel.text = string.Empty;
		}
		else
		{
			this._badgeIcon.alpha = 1f;
			this._badgeLabel.text = this._notifications.ToString();
		}
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x000A4D84 File Offset: 0x000A2F84
	private void OnBadgeTextureLoaded(Texture2D texture)
	{
		this._badgeIcon.mainTexture = texture;
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x000A4D94 File Offset: 0x000A2F94
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._badgeIconTexture);
	}

	// Token: 0x040018B9 RID: 6329
	private int _notifications;

	// Token: 0x040018BA RID: 6330
	private UILabel _badgeLabel;

	// Token: 0x040018BB RID: 6331
	private UITexture _badgeIcon;

	// Token: 0x040018BC RID: 6332
	private string _badgeIconTexture = "ui_misc/badge_circle";
}
