using System;

// Token: 0x020001E6 RID: 486
public abstract class PopupShowConditions
{
	// Token: 0x170001EF RID: 495
	// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00047430 File Offset: 0x00045630
	// (set) Token: 0x06000BEA RID: 3050 RVA: 0x00047438 File Offset: 0x00045638
	public string PopupName { get; protected set; }

	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000BEB RID: 3051 RVA: 0x00047444 File Offset: 0x00045644
	// (set) Token: 0x06000BEC RID: 3052 RVA: 0x0004744C File Offset: 0x0004564C
	public string ShowDurringScreen { get; protected set; }

	// Token: 0x170001F1 RID: 497
	// (get) Token: 0x06000BED RID: 3053 RVA: 0x00047458 File Offset: 0x00045658
	// (set) Token: 0x06000BEE RID: 3054 RVA: 0x00047460 File Offset: 0x00045660
	public bool ShowOnce { get; protected set; }

	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000BEF RID: 3055 RVA: 0x0004746C File Offset: 0x0004566C
	// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x00047474 File Offset: 0x00045674
	public bool SkipThisPopup { get; protected set; }

	// Token: 0x06000BF1 RID: 3057 RVA: 0x00047480 File Offset: 0x00045680
	public void SetConditions(string name, string showDurring, bool showOnce)
	{
		this.PopupName = name;
		this.ShowDurringScreen = showDurring;
		this.ShowOnce = showOnce;
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x00047498 File Offset: 0x00045698
	public virtual bool CheckShowConditions()
	{
		bool flag = false;
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.ShowDurringScreen) && ScreenManager.Instance.GetActiveScreen() != null && ScreenManager.Instance.GetActiveScreen().name == this.ShowDurringScreen)
		{
			flag = true;
		}
		if (PopupSequenceManager.PopupsShown.Contains(this.PopupName) && this.ShowOnce)
		{
			flag = false;
		}
		return flag;
	}
}
