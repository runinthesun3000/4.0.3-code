using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000120 RID: 288
[MenuItem(Path = "Actions/Tutorial Player Shifts")]
public class SequenceAction_TutorialPlayerShifts : EB.Sequence.Runtime.Action
{
	// Token: 0x060006BF RID: 1727 RVA: 0x000291F0 File Offset: 0x000273F0
	[Entry]
	public void Check()
	{
		this.Initialize();
		this.Activate();
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x00029200 File Offset: 0x00027400
	public override bool Update()
	{
		if (this.GearToCheckFor == 0)
		{
			if (this._prevGear != this._carEngine.Gear)
			{
				this._prevGear = this._carEngine.Gear;
				this.GearChanged.Invoke();
			}
		}
		else if (this._carEngine.Gear == this.GearToCheckFor)
		{
			this.GearChanged.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x00029274 File Offset: 0x00027474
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
			this._prevGear = this._carEngine.Gear;
		}
	}

	// Token: 0x04000661 RID: 1633
	[Property]
	public int GearToCheckFor;

	// Token: 0x04000662 RID: 1634
	[Trigger(EditorName = "Gear Changed")]
	public Trigger GearChanged = new Trigger();

	// Token: 0x04000663 RID: 1635
	private CarEngine _carEngine;

	// Token: 0x04000664 RID: 1636
	private int _prevGear;
}
