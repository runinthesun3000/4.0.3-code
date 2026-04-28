using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001E3 RID: 483
public class PopupSequenceManager : MonoBehaviour
{
	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000BDE RID: 3038 RVA: 0x000471B0 File Offset: 0x000453B0
	// (set) Token: 0x06000BDF RID: 3039 RVA: 0x000471B8 File Offset: 0x000453B8
	public static PopupSequenceManager Instance { get; private set; }

	// Token: 0x170001EE RID: 494
	// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x000471C0 File Offset: 0x000453C0
	// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x000471C8 File Offset: 0x000453C8
	public static List<string> PopupsShown { get; private set; }

	// Token: 0x06000BE2 RID: 3042 RVA: 0x000471D0 File Offset: 0x000453D0
	private void Awake()
	{
		PopupSequenceManager.Instance = this;
		PopupSequenceManager.PopupsShown = new List<string>();
		this._popupSequence = Tuning.Instance.PopupSequenceData;
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x00047200 File Offset: 0x00045400
	private void Update()
	{
		switch (this._state)
		{
		case PopupSequenceManager.PopupSequenceState.START:
			this._currentPopup = 0;
			this._state = PopupSequenceManager.PopupSequenceState.SHOW_CURRENT;
			break;
		case PopupSequenceManager.PopupSequenceState.SHOW_CURRENT:
			if (this._currentPopup >= this._popupSequence.Length)
			{
				this._state = PopupSequenceManager.PopupSequenceState.END;
			}
			else
			{
				Tuning.IntroPopupSequenceData introPopupSequenceData = this._popupSequence[this._currentPopup];
				if (this.ShouldShow(introPopupSequenceData))
				{
					ScreenManager.Instance.OpenPopup(this._currentPopupConditions.PopupName, true);
					PopupSequenceManager.PopupsShown.Add(this._currentPopupConditions.PopupName);
					this._state = PopupSequenceManager.PopupSequenceState.SHOWING;
				}
				else if (this._currentPopupConditions.SkipThisPopup)
				{
					PopupSequenceManager.PopupsShown.Add(this._currentPopupConditions.PopupName);
					this._state = PopupSequenceManager.PopupSequenceState.SHOW_NEXT;
				}
			}
			break;
		case PopupSequenceManager.PopupSequenceState.SHOW_NEXT:
			this._currentPopup++;
			if (this._currentPopup < this._popupSequence.Length)
			{
				this._state = PopupSequenceManager.PopupSequenceState.SHOW_CURRENT;
			}
			else
			{
				this._state = PopupSequenceManager.PopupSequenceState.END;
			}
			break;
		case PopupSequenceManager.PopupSequenceState.END:
			if (this.OnSequenceEnd != null)
			{
				this.OnSequenceEnd();
				this.OnSequenceEnd = null;
			}
			break;
		}
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x00047348 File Offset: 0x00045548
	private bool ShouldShow(Tuning.IntroPopupSequenceData popupData)
	{
		bool flag = false;
		if (this._currentPopupConditions == null || this._currentPopupConditions.PopupName != popupData.PopupName)
		{
			Type type = Type.GetType(popupData.ConditionClass.ToString());
			this._currentPopupConditions = (PopupShowConditions)Activator.CreateInstance(type);
		}
		if (this._currentPopupConditions != null)
		{
			this._currentPopupConditions.SetConditions(popupData.PopupName, popupData.BGScreenName, popupData.ShowOnce);
			flag = this._currentPopupConditions.CheckShowConditions();
		}
		return flag;
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x000473DC File Offset: 0x000455DC
	public void StartSequence()
	{
		this._state = PopupSequenceManager.PopupSequenceState.START;
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x000473E8 File Offset: 0x000455E8
	public void StopSequence()
	{
		this._state = PopupSequenceManager.PopupSequenceState.END;
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x000473F4 File Offset: 0x000455F4
	public void OnPopupClosed(string popupName)
	{
		if (this._currentPopupConditions != null && this._currentPopupConditions.PopupName == popupName)
		{
			this._currentPopupConditions = null;
			this._state = PopupSequenceManager.PopupSequenceState.SHOW_NEXT;
		}
	}

	// Token: 0x04000B44 RID: 2884
	private Tuning.IntroPopupSequenceData[] _popupSequence;

	// Token: 0x04000B45 RID: 2885
	public global::EB.Action OnSequenceEnd;

	// Token: 0x04000B46 RID: 2886
	private string[] _currentPopupData;

	// Token: 0x04000B47 RID: 2887
	private int _currentPopup;

	// Token: 0x04000B48 RID: 2888
	private PopupShowConditions _currentPopupConditions;

	// Token: 0x04000B49 RID: 2889
	private PopupSequenceManager.PopupSequenceState _state;

	// Token: 0x020001E4 RID: 484
	public enum ConditionClassName
	{
		// Token: 0x04000B4D RID: 2893
		ShowMOTD,
		// Token: 0x04000B4E RID: 2894
		ShowDailyReward,
		// Token: 0x04000B4F RID: 2895
		ShowFlashSale,
		// Token: 0x04000B50 RID: 2896
		ShowLevelUp,
		// Token: 0x04000B51 RID: 2897
		ShowTournament,
		// Token: 0x04000B52 RID: 2898
		ShowKeyboardControlUI,
		// Token: 0x04000B53 RID: 2899
		ShowControlUI
	}

	// Token: 0x020001E5 RID: 485
	private enum PopupSequenceState
	{
		// Token: 0x04000B55 RID: 2901
		START,
		// Token: 0x04000B56 RID: 2902
		SHOW_CURRENT,
		// Token: 0x04000B57 RID: 2903
		SHOW_NEXT,
		// Token: 0x04000B58 RID: 2904
		SHOWING,
		// Token: 0x04000B59 RID: 2905
		END
	}
}
