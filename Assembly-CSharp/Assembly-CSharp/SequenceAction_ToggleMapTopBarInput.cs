using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000110 RID: 272
[MenuItem(Path = "Actions/Toggle Map Top Bar Input")]
public class SequenceAction_ToggleMapTopBarInput : EB.Sequence.Runtime.Action
{
	// Token: 0x06000686 RID: 1670 RVA: 0x00027CA8 File Offset: 0x00025EA8
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapTopBarUI componentInChildren = screen.GetComponentInChildren<MapTopBarUI>();
			if (componentInChildren != null)
			{
				componentInChildren.ToggleInput(true);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00027CF8 File Offset: 0x00025EF8
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapTopBarUI componentInChildren = screen.GetComponentInChildren<MapTopBarUI>();
			if (componentInChildren != null)
			{
				componentInChildren.ToggleInput(false);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000617 RID: 1559
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
