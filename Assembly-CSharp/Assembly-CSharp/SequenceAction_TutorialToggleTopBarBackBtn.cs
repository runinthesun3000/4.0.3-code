using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000124 RID: 292
[MenuItem(Path = "Actions/Tutorial Toggle Top Bar Back Btn")]
public class SequenceAction_TutorialToggleTopBarBackBtn : EB.Sequence.Runtime.Action
{
	// Token: 0x060006C9 RID: 1737 RVA: 0x000293F4 File Offset: 0x000275F4
	[Entry]
	public void EnableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(true);
		this.Enabled.Invoke();
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x00029428 File Offset: 0x00027628
	[Entry]
	public void DisableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(false);
		this.Disabled.Invoke();
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x0002945C File Offset: 0x0002765C
	private void Initialize()
	{
		if (this._topBarUI != null)
		{
			return;
		}
		this._topBarUI = ScreenManager.Instance.gameObject.GetComponentInChildren<TopBarUI>();
	}

	// Token: 0x0400066C RID: 1644
	[Trigger(EditorName = "Enabled")]
	public Trigger Enabled = new Trigger();

	// Token: 0x0400066D RID: 1645
	[Trigger(EditorName = "Disabled")]
	public Trigger Disabled = new Trigger();

	// Token: 0x0400066E RID: 1646
	private TopBarUI _topBarUI;
}
