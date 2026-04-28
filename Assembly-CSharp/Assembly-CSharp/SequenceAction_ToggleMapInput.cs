using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010E RID: 270
[MenuItem(Path = "Actions/Toggle Map Input")]
public class SequenceAction_ToggleMapInput : EB.Sequence.Runtime.Action
{
	// Token: 0x06000681 RID: 1665 RVA: 0x00027B08 File Offset: 0x00025D08
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				component.IgnoreInput = false;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00027B58 File Offset: 0x00025D58
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				component.IgnoreInput = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000610 RID: 1552
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
