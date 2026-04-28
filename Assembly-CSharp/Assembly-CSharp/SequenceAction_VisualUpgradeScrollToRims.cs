using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000129 RID: 297
[MenuItem(Path = "Actions/Visual Scroll to Rims")]
public class SequenceAction_VisualUpgradeScrollToRims : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006D3 RID: 1747 RVA: 0x000295EC File Offset: 0x000277EC
	[Entry]
	public void Start()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._dragPanel = screen.GetComponentInChildren<UIDraggablePanel>();
			if (this._dragPanel != null)
			{
				Coroutines.Run(this.ScrollToRims());
			}
			else
			{
				this.FailedToStart.Invoke();
			}
		}
		else
		{
			this.FailedToStart.Invoke();
		}
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x00029660 File Offset: 0x00027860
	private IEnumerator ScrollToRims()
	{
		this.Started.Invoke();
		while (this._displacement > 0f)
		{
			float delta = global::UnityEngine.Time.deltaTime * this._speed;
			this._displacement -= delta;
			this._dragPanel.MoveRelative(Vector3.left * delta);
			yield return null;
		}
		this.Completed.Invoke();
		yield break;
	}

	// Token: 0x04000679 RID: 1657
	[Trigger]
	public Trigger Completed = new Trigger();

	// Token: 0x0400067A RID: 1658
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x0400067B RID: 1659
	[Trigger]
	public Trigger FailedToStart = new Trigger();

	// Token: 0x0400067C RID: 1660
	[Property]
	public float _speed = 1f;

	// Token: 0x0400067D RID: 1661
	private float _displacement = 500f;

	// Token: 0x0400067E RID: 1662
	private UIDraggablePanel _dragPanel;
}
