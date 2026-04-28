using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010C RID: 268
[MenuItem(Path = "Actions/Toggle Visual UI Input")]
public class SequenceAction_ToggleInputVisualUpgUI : EB.Sequence.Runtime.Action
{
	// Token: 0x0600067B RID: 1659 RVA: 0x0002798C File Offset: 0x00025B8C
	[Entry]
	public void TurnInputOn()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			VisualUpgradeUI component = screen.GetComponent<VisualUpgradeUI>();
			if (component != null)
			{
				component.AllowInput = true;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x000279DC File Offset: 0x00025BDC
	[Entry]
	public void TurnInputOff()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			VisualUpgradeUI component = screen.GetComponent<VisualUpgradeUI>();
			if (component != null)
			{
				component.AllowInput = false;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0400060E RID: 1550
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
