using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000FA RID: 250
[MenuItem(Path = "Actions/Show Loading Screen")]
public class SequenceAction_ShowLoadingScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000646 RID: 1606 RVA: 0x00026830 File Offset: 0x00024A30
	[Entry]
	public void Open()
	{
		global::EB.Debug.Log("ShowLoadingScreen: " + this.Show.ToString(), new object[0]);
		ScreenManager.Instance.DisplayLoadingScreen(this.Show, "ResetGarage");
		if (!this.Show)
		{
			this.Out.Invoke();
		}
		else
		{
			this.Activate();
		}
	}

	// Token: 0x06000647 RID: 1607 RVA: 0x00026894 File Offset: 0x00024A94
	public override bool Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(ScreenManager.Instance.gameObject, "LoadingUI");
		if (objectExactMatch != null && objectExactMatch.activeInHierarchy)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040005CE RID: 1486
	[Property]
	public bool Show = true;

	// Token: 0x040005CF RID: 1487
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
