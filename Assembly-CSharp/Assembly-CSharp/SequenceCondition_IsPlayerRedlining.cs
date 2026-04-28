using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013A RID: 314
[MenuItem(Path = "Conditions/Is Player Redlining")]
public class SequenceCondition_IsPlayerRedlining : Condition
{
	// Token: 0x060006FB RID: 1787 RVA: 0x0002A24C File Offset: 0x0002844C
	[Entry]
	public void Start()
	{
		this._doCheck = true;
		this.Activate();
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0002A25C File Offset: 0x0002845C
	[Entry]
	public void End()
	{
		this._doCheck = false;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x0002A268 File Offset: 0x00028468
	public override bool Update()
	{
		if (this._playerEngine == null)
		{
			return false;
		}
		if (this.PlayerStartedRace() && this._playerEngine.RPM > this._playerEngine.PerfectShiftRPM && this._playerEngine.Gear < this._playerEngine.CarGear.GetTotalGears())
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return this._doCheck;
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x0002A2F0 File Offset: 0x000284F0
	public override bool Activate()
	{
		this._playerEngine = null;
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerEngine = gameObject.GetComponentInChildren<CarEngine>();
		}
		if (this._playerEngine == null)
		{
			global::EB.Debug.LogError("IsPlayerRedlining: Cannot find Player Car Engine!", new object[0]);
			return false;
		}
		return base.Activate();
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0002A350 File Offset: 0x00028550
	private bool PlayerStartedRace()
	{
		return RaceManager.Instance != null && RaceManager.Instance.LocalPlayerController != null && RaceManager.Instance.LocalPlayerController.RaceState == PlayerController.RACE_STATE.STARTED;
	}

	// Token: 0x040006B8 RID: 1720
	[Trigger(EditorName = "True")]
	public Trigger True = new Trigger();

	// Token: 0x040006B9 RID: 1721
	[Trigger(EditorName = "False")]
	public Trigger False = new Trigger();

	// Token: 0x040006BA RID: 1722
	private bool _doCheck;

	// Token: 0x040006BB RID: 1723
	private CarEngine _playerEngine;
}
