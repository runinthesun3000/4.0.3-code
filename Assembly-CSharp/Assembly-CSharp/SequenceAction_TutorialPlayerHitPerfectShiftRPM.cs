using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011E RID: 286
[MenuItem(Path = "Actions/Tutorial Player Hit Perfectd Shift RPM")]
public class SequenceAction_TutorialPlayerHitPerfectShiftRPM : EB.Sequence.Runtime.Action
{
	// Token: 0x060006B7 RID: 1719 RVA: 0x00029038 File Offset: 0x00027238
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x00029048 File Offset: 0x00027248
	public override bool Update()
	{
		if (this.GearToCheckFor != 0 && this._carEngine.Gear != this.GearToCheckFor - 1)
		{
			return true;
		}
		if (this._carEngine.RPM > this._carEngine.PerfectShiftRPM * 0.975f && this._carEngine.RPM < this._carEngine.PerfectShiftRPM * 1.025f)
		{
			this.PerfectShiftRPMHit.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x000290CC File Offset: 0x000272CC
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

	// Token: 0x0400065B RID: 1627
	[Property]
	public int GearToCheckFor;

	// Token: 0x0400065C RID: 1628
	[Trigger(EditorName = "Perfect RPM Hit")]
	public Trigger PerfectShiftRPMHit = new Trigger();

	// Token: 0x0400065D RID: 1629
	private CarEngine _carEngine;
}
