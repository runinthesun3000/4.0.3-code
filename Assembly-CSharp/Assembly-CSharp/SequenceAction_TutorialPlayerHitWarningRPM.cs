using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011F RID: 287
[MenuItem(Path = "Actions/Tutorial Player Hit Warning RPM")]
public class SequenceAction_TutorialPlayerHitWarningRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006BB RID: 1723 RVA: 0x00029124 File Offset: 0x00027324
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00029134 File Offset: 0x00027334
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.775f)
		{
			this.WarningRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x00029198 File Offset: 0x00027398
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

	// Token: 0x0400065E RID: 1630
	[Property]
	public int GearToCheckFor;

	// Token: 0x0400065F RID: 1631
	[Trigger(EditorName = "Warning RPM Hit")]
	public Trigger WarningRPMHit = new Trigger();

	// Token: 0x04000660 RID: 1632
	private CarEngine _carEngine;
}
