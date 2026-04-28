using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class StreakEndedUI : PopupScript
{
	// Token: 0x060013C3 RID: 5059 RVA: 0x0007E354 File Offset: 0x0007C554
	protected override void OnStart()
	{
		base.OnStart();
		UIUtils.SetLabelContents(Util.GetObjectExactMatch(base.gameObject, "LabelBonusValue"), Localizer.Format("ID_UI_MAP_ONLINE_BONUS", new object[] { OnlineRaceUIHelper.GetCurrentDisplayBonus() }));
		UIUtils.SetLabelContents(Util.GetObjectExactMatch(base.gameObject, "LabelStreakValue"), OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonContinue");
		if (objectExactMatch != null)
		{
			int onlineRaceStreakContinueCost = Tuning.Instance.GetOnlineRaceStreakContinueCost(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
			UIUtils.SetLabelContents(objectExactMatch, "LabelCost", onlineRaceStreakContinueCost.ToString());
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "XPLabel");
			if (objectExactMatch2 != null)
			{
				UILabel component = objectExactMatch2.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_HUD_BONUS";
					UILabel uilabel = component;
					uilabel.text = uilabel.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(onlineRaceStreakContinueCost, true));
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "StreakProgress");
		if (objectExactMatch3 != null)
		{
			StreakProgress component2 = objectExactMatch3.GetComponent<StreakProgress>();
			if (component2 != null)
			{
				component2.Init(4, OnlineRaceManager.Instance.GetOnlineRaceTotalStreak(), Util.GetObjectExactMatch(base.gameObject, "bestStreak"), true, false, false);
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "LabelBonusMaxedOut");
		NGUITools.SetActive(objectExactMatch4, OnlineRaceManager.Instance.IsMultiplierMax);
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			if (this.stampAnimations[i] != null)
			{
				NGUITools.SetActive(this.stampAnimations[i].gameObject, false);
			}
		}
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x0007E538 File Offset: 0x0007C738
	private IEnumerator DoAnimations()
	{
		for (int i = 0; i < this.stampAnimations.Length; i++)
		{
			float delay = 0f;
			if (i < this.stampAnimationDelays.Length)
			{
				delay = this.stampAnimationDelays[i];
			}
			yield return new WaitForSeconds(delay);
			if (this.stampAnimations[i] != null && (this.stampAnimations[i].name != "Animate2" || OnlineRaceManager.Instance.IsMultiplierMax))
			{
				this.stampAnimations[i].Begin(1f, false);
			}
		}
		yield break;
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0007E554 File Offset: 0x0007C754
	public void SetCallback(global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this._callback = callback;
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0007E560 File Offset: 0x0007C760
	public new void OnBackClicked()
	{
		this.Close(base.gameObject);
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x0007E570 File Offset: 0x0007C770
	private void OnDecline(GameObject caller)
	{
		OnlineRaceManager.Instance.ResetAll();
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x0007E58C File Offset: 0x0007C78C
	private void OnContinue(GameObject caller)
	{
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		int xpAward = Economy.CalculateXPForHardSpent(Tuning.Instance.OnlineRaceStreakContinue, true);
		int cost = Tuning.Instance.GetOnlineRaceStreakContinueCost(OnlineRaceManager.Instance.GetOnlineRaceTotalStreak());
		WalletListener.Instance.Debit(cost, "extend_streak", xpAward, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (result)
			{
				this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
				OnlineRaceManager.Instance.RaceState = OnlineRaceManager.RACE_STATE.WON;
				OnlineRaceManager.Instance.ResetTimer();
				Hashtable hashtable = new Hashtable();
				hashtable["hard"] = cost;
				hashtable["xp"] = xpAward;
				hashtable["totalXp"] = Profile.Instance.XP;
				hashtable["totalCoins"] = Profile.Instance.SoftCurrency;
				Telemetry.Event("custom/online_race_streak_continue", 1, hashtable);
				this.ClosePopup();
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
		}));
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x0007E61C File Offset: 0x0007C81C
	protected override void Close(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CLOSE;
		base.ClosePopup();
	}

	// Token: 0x040013AC RID: 5036
	public StampAnimation[] stampAnimations = new StampAnimation[0];

	// Token: 0x040013AD RID: 5037
	public float[] stampAnimationDelays = new float[0];
}
