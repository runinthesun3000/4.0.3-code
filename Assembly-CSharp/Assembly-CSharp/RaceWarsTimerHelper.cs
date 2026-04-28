using System;
using EB;
using UnityEngine;

// Token: 0x020002D1 RID: 721
public class RaceWarsTimerHelper : MonoBehaviour
{
	// Token: 0x06001542 RID: 5442 RVA: 0x0008BEEC File Offset: 0x0008A0EC
	private void Start()
	{
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._timerLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Timer_Label"));
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x0008BF24 File Offset: 0x0008A124
	private void Update()
	{
		this.UpdateTimerLabel();
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x0008BF2C File Offset: 0x0008A12C
	private void UpdateTimerLabel()
	{
		if (RaceWarsManager.Instance.RWChallengeInfo == null)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() > 0f)
		{
			string text = Localizer.FormatTime(this._challengeInfo.GetChallengeTimeRemaining(), true);
			if (this._timerLabel != null && !string.IsNullOrEmpty(text))
			{
				UIUtils.SetLabelContents(this._timerLabel.gameObject, text);
			}
		}
		else if ((ScreenManager.Instance.IsScreenOpen("GarageUI") || ScreenManager.Instance.IsScreenOpen("MapUI")) && !ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			NGUITools.SetActive(base.gameObject, false);
		}
		else
		{
			string text2 = Localizer.FormatTime(0, true);
			if (this._timerLabel != null && !string.IsNullOrEmpty(text2))
			{
				UIUtils.SetLabelContents(this._timerLabel.gameObject, text2);
			}
		}
	}

	// Token: 0x04001537 RID: 5431
	private UILabel _timerLabel;

	// Token: 0x04001538 RID: 5432
	private RaceWarsManager.ChallengeInfo _challengeInfo;
}
