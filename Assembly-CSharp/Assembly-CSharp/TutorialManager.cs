using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class TutorialManager : MonoBehaviour
{
	// Token: 0x1700019C RID: 412
	// (get) Token: 0x060009BE RID: 2494 RVA: 0x0003902C File Offset: 0x0003722C
	// (set) Token: 0x060009BF RID: 2495 RVA: 0x00039034 File Offset: 0x00037234
	public static TutorialManager Instance { get; set; }

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0003903C File Offset: 0x0003723C
	public int CurrentTutorialId
	{
		get
		{
			return this._currentActiveTutorial;
		}
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x00039044 File Offset: 0x00037244
	private void Awake()
	{
		TutorialManager.Instance = this;
		base.useGUILayout = false;
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0003905C File Offset: 0x0003725C
	public void ActivateNextAvailableTutorial(int tutorialID)
	{
		if (tutorialID > 17)
		{
			this._currentActiveTutorial = 0;
			return;
		}
		this._currentActiveTutorial = tutorialID;
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00039078 File Offset: 0x00037278
	public bool IsTutorialCompleted()
	{
		return Profile.Instance.LastCompletedTutorialId >= 17;
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0003908C File Offset: 0x0003728C
	public bool IsTutorialInGarage()
	{
		switch (Profile.Instance.LastCompletedTutorialId)
		{
		case 7:
		case 8:
		case 9:
		case 14:
		case 15:
		case 16:
			return true;
		}
		return false;
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x000390DC File Offset: 0x000372DC
	private void Update()
	{
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x000390E0 File Offset: 0x000372E0
	public static string GetTutorialRaceId(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
		case 3:
			return "tutorial_01";
		case 4:
		case 5:
			return "tutorial_02";
		case 10:
			return "e_drift_ladder_01";
		}
		return string.Empty;
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0003913C File Offset: 0x0003733C
	public static int GetCorrectedLastCompletedTutorialID(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
			return 0;
		case 4:
		case 5:
			return 3;
		case 9:
			return 8;
		case 10:
			return 9;
		case 12:
			return 11;
		}
		return tutorialID;
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x00039198 File Offset: 0x00037398
	public bool IsArrowEnabled(string id)
	{
		return this.arrowsRequested.Contains(id);
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x000391A8 File Offset: 0x000373A8
	public void EnableArrow(string id, bool bState)
	{
		if (bState)
		{
			if (!this.arrowsRequested.Contains(id))
			{
				this.arrowsRequested.Add(id);
			}
		}
		else
		{
			this.arrowsRequested.Remove(id);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x000391F4 File Offset: 0x000373F4
	private List<UITutorialArrow> GetList(string id)
	{
		List<UITutorialArrow> list = null;
		if (!this.activeIds.TryGetValue(id, out list))
		{
			list = new List<UITutorialArrow>();
			this.activeIds[id] = list;
		}
		return list;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0003922C File Offset: 0x0003742C
	public void RegisterArrow(string id, UITutorialArrow arrow)
	{
		if (string.IsNullOrEmpty(id))
		{
			return;
		}
		List<UITutorialArrow> list = this.GetList(id);
		if (!list.Contains(arrow))
		{
			list.Add(arrow);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x00039268 File Offset: 0x00037468
	public void UnRegisterArrow(string id, UITutorialArrow arrow)
	{
		List<UITutorialArrow> list = this.GetList(id);
		list.Remove(arrow);
		if (list.Count == 0)
		{
			this.activeIds.Remove(id);
		}
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x000392A0 File Offset: 0x000374A0
	public void ProcessArrow(string id)
	{
		List<UITutorialArrow> list = this.GetList(id);
		bool flag = this.arrowsRequested.Contains(id);
		foreach (UITutorialArrow uitutorialArrow in list)
		{
			if (uitutorialArrow != null)
			{
				if (flag)
				{
					uitutorialArrow.ShowArrow();
				}
				else
				{
					uitutorialArrow.HideArrow();
				}
			}
		}
	}

	// Token: 0x0400092A RID: 2346
	public const int TOTAL_TUTORIALS = 17;

	// Token: 0x0400092B RID: 2347
	public static int[] TutorialIdsToSkip = new int[] { 12, 13 };

	// Token: 0x0400092C RID: 2348
	private int _currentActiveTutorial;

	// Token: 0x0400092D RID: 2349
	private Dictionary<string, List<UITutorialArrow>> activeIds = new Dictionary<string, List<UITutorialArrow>>();

	// Token: 0x0400092E RID: 2350
	private List<string> arrowsRequested = new List<string>();

	// Token: 0x020001A9 RID: 425
	public enum TUTORIAL_UI_ELEMENTS
	{
		// Token: 0x04000931 RID: 2353
		None,
		// Token: 0x04000932 RID: 2354
		BG,
		// Token: 0x04000933 RID: 2355
		PERFECT_RPM_ARROW,
		// Token: 0x04000934 RID: 2356
		PERFECT_SHIFT_RPM_ARROW,
		// Token: 0x04000935 RID: 2357
		MESSAGE,
		// Token: 0x04000936 RID: 2358
		GEAR_ARROW,
		// Token: 0x04000937 RID: 2359
		NOS_ARROW,
		// Token: 0x04000938 RID: 2360
		PROMPT,
		// Token: 0x04000939 RID: 2361
		WELCOME,
		// Token: 0x0400093A RID: 2362
		INSTRUCTION,
		// Token: 0x0400093B RID: 2363
		BLOCKER_BG
	}
}
