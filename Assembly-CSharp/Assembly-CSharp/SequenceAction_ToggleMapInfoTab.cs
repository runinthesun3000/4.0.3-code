using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010D RID: 269
[MenuItem(Path = "Actions/Toggle Map Info Tab")]
public class SequenceAction_ToggleMapInfoTab : EB.Sequence.Runtime.Action
{
	// Token: 0x0600067E RID: 1662 RVA: 0x00027A40 File Offset: 0x00025C40
	[Entry]
	public void Show()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				NGUITools.SetActive(component._infoPanel, true);
				component.Show(0f);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00027AA0 File Offset: 0x00025CA0
	[Entry]
	public void Hide()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			if (component != null)
			{
				NGUITools.SetActive(component._infoPanel, false);
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0400060F RID: 1551
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
