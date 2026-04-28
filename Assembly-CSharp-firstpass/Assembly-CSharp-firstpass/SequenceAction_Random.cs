using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EB RID: 235
[MenuItem(Path = "Actions/Random")]
public class SequenceAction_Random : EB.Sequence.Runtime.Action
{
	// Token: 0x06000743 RID: 1859 RVA: 0x00024B00 File Offset: 0x00022D00
	public override void Init()
	{
		base.Init();
		float num = 0f;
		for (int i = 0; i < this.Probabilities.Length; i++)
		{
			num += (float)this.Probabilities[i];
		}
		float num2 = 0f;
		this._ranges = new float[this.Probabilities.Length];
		for (int j = 0; j < this.Probabilities.Length; j++)
		{
			num2 += (float)this.Probabilities[j] / num;
			this._ranges[j] = num2;
		}
		this.Triggers = new Trigger[this.Probabilities.Length];
		for (int k = 0; k < this.Triggers.Length; k++)
		{
			this.Triggers[k] = new Trigger();
		}
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x00024BC8 File Offset: 0x00022DC8
	[Entry]
	public void RollTheDice()
	{
		this.Activate();
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00024BD4 File Offset: 0x00022DD4
	public override bool Update()
	{
		float value = global::UnityEngine.Random.value;
		for (int i = 0; i < this._ranges.Length; i++)
		{
			if (value <= this._ranges[i])
			{
				this.Triggers[i].Invoke();
				break;
			}
		}
		return false;
	}

	// Token: 0x0400046A RID: 1130
	[Property]
	public int[] Probabilities = new int[0];

	// Token: 0x0400046B RID: 1131
	private float[] _ranges;

	// Token: 0x0400046C RID: 1132
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
