using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D9 RID: 217
[MenuItem(Path = "Actions/Open Gacha Screen")]
public class SequenceAction_OpenGachaUI : EB.Sequence.Runtime.Action
{
	// Token: 0x060005ED RID: 1517 RVA: 0x00024718 File Offset: 0x00022918
	[Entry]
	public void Open()
	{
		GameObject gameObject = ScreenManager.Instance.OpenScreen("GachaUI", false);
		if (!string.IsNullOrEmpty(this.GachaSet))
		{
			GachaUI component = gameObject.GetComponent<GachaUI>();
			if (component != null)
			{
				component._gachaSet = this.GachaSet;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000564 RID: 1380
	[Property]
	public string GachaSet = string.Empty;

	// Token: 0x04000565 RID: 1381
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
