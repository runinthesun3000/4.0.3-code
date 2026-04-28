using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C7 RID: 199
[MenuItem(Path = "Actions/Heist Reward")]
public class SequenceAction_HeistReward : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000584 RID: 1412 RVA: 0x000224FC File Offset: 0x000206FC
	[Entry]
	public void ShowReward()
	{
		if (RaceManager.Instance.HasPlayerWon() && Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) == 1)
		{
			string heistReward = RaceManager.Instance.RaceData.heistReward;
			string heistHardCurrencyReward = RaceManager.Instance.RaceData.heistHardCurrencyReward;
			string heistRewardTexture = RaceManager.Instance.RaceData.heistRewardTexture;
			int num = 0;
			if (!int.TryParse(heistReward, out num))
			{
				num = 0;
			}
			int num2 = 0;
			if (!int.TryParse(heistHardCurrencyReward, out num2))
			{
				num2 = 0;
			}
			if (num == 0 && num2 == 0 && string.IsNullOrEmpty(heistReward))
			{
				this.Out.Invoke();
				return;
			}
			GameObject gameObject = ScreenManager.Instance.OpenPopup("PurchaseConfirmUI", true);
			if (gameObject != null)
			{
				PurchaseConfirmUI component = gameObject.GetComponent<PurchaseConfirmUI>();
				if (component != null)
				{
					bool flag = PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f;
					if (flag)
					{
						num += Mathf.RoundToInt((float)num * Tuning.Instance.PremiumAccountCoinsBonus);
					}
					string text = ((num <= 0 && num2 <= 0) ? Localizer.Format("ID_UI_HEIST_RESULTS_DESC_UNLOCK", new object[] { Localizer.GetString(heistReward) }) : "ID_UI_HEIST_RESULTS_DESC_MONEY");
					component.SetParam("ID_UI_HEIST_RESULTS_TITLE", "ID_UI_HEIST_RESULTS_SUB", text, heistRewardTexture, 0, num, num2, delegate(PopupScript.CALLBACK_BUTTON button)
					{
						Profile.Instance.GrantCachedRewards("heist");
						Profile.Instance.GrantCachedRewards("heistHardCurrency");
						this.Out.Invoke();
					});
					if (flag && num > 0)
					{
						component.BeginStamp();
					}
				}
			}
		}
		else
		{
			this.Out.Invoke();
		}
	}

	// Token: 0x04000524 RID: 1316
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
