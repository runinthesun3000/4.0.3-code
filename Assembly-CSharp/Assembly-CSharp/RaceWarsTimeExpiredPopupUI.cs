using System;
using EB;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public class RaceWarsTimeExpiredPopupUI : PopupScript
{
	// Token: 0x0600153D RID: 5437 RVA: 0x0008BDCC File Offset: 0x00089FCC
	protected override void OnAwake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this.currentStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Streak"));
		this.updatedStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_UpdatedStreak"));
		this.currentStreakLabel.text = this._playerInfo.currentStreak.ToString();
		int num = Mathf.FloorToInt((float)this._playerInfo.currentStreak / 3f) * 3;
		this.updatedStreakLabel.text = num.ToString();
		base.OnAwake();
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x0008BE84 File Offset: 0x0008A084
	protected override void OnStart()
	{
		if (ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			ScreenManager.Instance.CloseScreen("RaceWarsChallengePopupUI");
			UICameraController.Instance.ToggleEnableInput(true);
		}
		base.OnStart();
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0008BEC8 File Offset: 0x0008A0C8
	private void OnOkClicked()
	{
		RaceWarsManager.Instance.ReportTimeOut();
		this.OnClose();
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x0008BEDC File Offset: 0x0008A0DC
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04001532 RID: 5426
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001533 RID: 5427
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001534 RID: 5428
	private UILabel currentStreakLabel;

	// Token: 0x04001535 RID: 5429
	private UILabel updatedStreakLabel;

	// Token: 0x04001536 RID: 5430
	public static bool _timeoutOpen;
}
