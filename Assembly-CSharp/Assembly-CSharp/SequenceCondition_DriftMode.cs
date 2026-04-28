using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200012C RID: 300
[MenuItem(Path = "Conditions/Drift Mode")]
public class SequenceCondition_DriftMode : Condition
{
	// Token: 0x060006DB RID: 1755 RVA: 0x000297B0 File Offset: 0x000279B0
	public override bool Update()
	{
		if (this._playerController == null)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				this._playerController = gameObject.GetComponentInChildren<PlayerController>();
			}
		}
		if (this._playerController != null)
		{
			PlayerController.DRIFT_STATE driftState = this._playerController.DriftState;
			if (driftState != PlayerController.DRIFT_STATE.NONE)
			{
				if (driftState == PlayerController.DRIFT_STATE.DRIFTING)
				{
					this.Drifting.Invoke();
				}
			}
			else
			{
				this.None.Invoke();
			}
		}
		return false;
	}

	// Token: 0x04000683 RID: 1667
	[Trigger]
	public Trigger None = new Trigger();

	// Token: 0x04000684 RID: 1668
	[Trigger]
	public Trigger Drifting = new Trigger();

	// Token: 0x04000685 RID: 1669
	private PlayerController _playerController;
}
