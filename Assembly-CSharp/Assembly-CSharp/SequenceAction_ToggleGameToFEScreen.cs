using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010B RID: 267
[MenuItem(Path = "Actions/Toggle Game To FE Screen")]
public class SequenceAction_ToggleGameToFEScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x06000678 RID: 1656 RVA: 0x00027854 File Offset: 0x00025A54
	[Entry]
	public void Open()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			if (UserGuideManager.Instance.MustLoadPerformanceUpgrade())
			{
				ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
				ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", this.ShowPreviousScreen);
				UICameraController.Instance.SelectionMade("PERFORMANCE");
				this.screenLoaded = true;
			}
		}
		if (!this.screenLoaded)
		{
			ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
		}
		this.Out.Invoke();
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x000278F4 File Offset: 0x00025AF4
	public override bool Update()
	{
		if (this.waitingForInfo)
		{
			if (ScreenManager.Instance.GetScreen("LoadingTokenInfo") == null)
			{
				ScreenManager.Instance.DisplayLoadingScreen(true, "LoadingTokenInfo");
			}
			if (CarTokenManager.Instance.GotTokenInfo)
			{
				ScreenManager.Instance.DisplayLoadingScreen(false, "LoadingTokenInfo");
				ScreenManager.Instance.OpenScreen("MyCarsUI", this.ShowPreviousScreen);
				this.waitingForInfo = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400060A RID: 1546
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x0400060B RID: 1547
	private bool screenLoaded;

	// Token: 0x0400060C RID: 1548
	private bool waitingForInfo;

	// Token: 0x0400060D RID: 1549
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
