using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000114 RID: 276
[MenuItem(Path = "Actions/Toggle Screen")]
public class SequenceAction_ToggleScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000693 RID: 1683 RVA: 0x00027EDC File Offset: 0x000260DC
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenScreen(this.UIScreenName, this.ShowPreviousScreen);
		this.Out.Invoke();
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x00027F0C File Offset: 0x0002610C
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIScreenName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.CloseScreen(this.UIScreenName);
		this.Out.Invoke();
	}

	// Token: 0x04000620 RID: 1568
	[Property]
	public string UIScreenName;

	// Token: 0x04000621 RID: 1569
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x04000622 RID: 1570
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
