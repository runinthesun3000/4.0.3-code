using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000112 RID: 274
[MenuItem(Path = "Actions/Toggle Popup")]
public class SequenceAction_TogglePopup : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600068C RID: 1676 RVA: 0x00027DBC File Offset: 0x00025FBC
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenPopup(this.UIPopupName, this.EnableBlocker);
		this.Out.Invoke();
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00027DEC File Offset: 0x00025FEC
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIPopupName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.ClosePopup(this.UIPopupName);
		this.Out.Invoke();
	}

	// Token: 0x0400061A RID: 1562
	[Property]
	public string UIPopupName;

	// Token: 0x0400061B RID: 1563
	[Property]
	public bool EnableBlocker;

	// Token: 0x0400061C RID: 1564
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
