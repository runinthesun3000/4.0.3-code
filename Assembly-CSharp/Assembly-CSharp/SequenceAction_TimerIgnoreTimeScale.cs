using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000107 RID: 263
[MenuItem(Path = "Actions/Timer Ignore Time Scale")]
public class SequenceAction_TimerIgnoreTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x06000667 RID: 1639 RVA: 0x00027594 File Offset: 0x00025794
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x000275B8 File Offset: 0x000257B8
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x000275C4 File Offset: 0x000257C4
	[Entry]
	public void Continue()
	{
		this._running = true;
		this.Activate();
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x000275D4 File Offset: 0x000257D4
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x000275E4 File Offset: 0x000257E4
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		this._remaining -= Time.deltaTime * (1f / Time.timeScale);
		this.RemainingTime.Value = this._remaining;
		if (this._remaining > 0f)
		{
			return true;
		}
		this.OnTimer.Invoke();
		if (this.OneShot)
		{
			return false;
		}
		this.Start();
		return true;
	}

	// Token: 0x040005FD RID: 1533
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x040005FE RID: 1534
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x040005FF RID: 1535
	[Property]
	public bool OneShot;

	// Token: 0x04000600 RID: 1536
	private float _remaining;

	// Token: 0x04000601 RID: 1537
	private bool _running;

	// Token: 0x04000602 RID: 1538
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
