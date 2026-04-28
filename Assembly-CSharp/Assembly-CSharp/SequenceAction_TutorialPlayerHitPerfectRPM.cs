using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011D RID: 285
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd RPM")]
public class SequenceAction_TutorialPlayerHitPerfectRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006B3 RID: 1715 RVA: 0x00028F70 File Offset: 0x00027170
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x00028F80 File Offset: 0x00027180
	public override bool Update()
	{
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.9f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.15f)
		{
			this.PerfectRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x00028FE0 File Offset: 0x000271E0
	private void Initialize()
	{
		if (this._carEngine != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._carEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x04000659 RID: 1625
	private CarEngine _carEngine;

	// Token: 0x0400065A RID: 1626
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectRPMHit = new Trigger();
}
