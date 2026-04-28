using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[MenuItem(Path = "Actions/Timer")]
public class SequenceAction_Timer : EB.Sequence.Runtime.Action
{
	// Token: 0x06000757 RID: 1879 RVA: 0x00025198 File Offset: 0x00023398
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
		this._pause = false;
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x000251CC File Offset: 0x000233CC
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x000251D8 File Offset: 0x000233D8
	[Entry]
	public void Pause()
	{
		this._pause = true;
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x000251E4 File Offset: 0x000233E4
	[Entry]
	public void Continue()
	{
		this._running = true;
		this._pause = false;
		this.Activate();
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x000251FC File Offset: 0x000233FC
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0002520C File Offset: 0x0002340C
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		if (this._pause)
		{
			return true;
		}
		this._remaining -= Time.deltaTime;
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

	// Token: 0x0400048E RID: 1166
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x0400048F RID: 1167
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x04000490 RID: 1168
	[Property]
	public bool OneShot;

	// Token: 0x04000491 RID: 1169
	private float _remaining;

	// Token: 0x04000492 RID: 1170
	private bool _running;

	// Token: 0x04000493 RID: 1171
	private bool _pause;

	// Token: 0x04000494 RID: 1172
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
