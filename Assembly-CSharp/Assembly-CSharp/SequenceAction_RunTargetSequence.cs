using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EC RID: 236
[MenuItem(Path = "Actions/Run Target Sequence")]
public class SequenceAction_RunTargetSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000627 RID: 1575 RVA: 0x000260D8 File Offset: 0x000242D8
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.SequenceName.Value);
		if (@object != null)
		{
			this.sequence = global::UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject;
			this.sequence.name = @object.name;
			if (GameObject.Find("Sequences") == null)
			{
				GameObject gameObject = new GameObject("Sequences");
			}
			this.sequence.transform.parent = GameObject.Find("Sequences").transform;
			this.isRun = true;
			this.Started.Invoke();
			if (this.Sequence.IsNull)
			{
				return;
			}
			this.Sequence.Value = this.sequence;
		}
		else
		{
			global::EB.Debug.LogError("Unable to find sequence " + this.SequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x06000628 RID: 1576 RVA: 0x000261D0 File Offset: 0x000243D0
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040005A6 RID: 1446
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x040005A7 RID: 1447
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable Sequence = Variable.Null;

	// Token: 0x040005A8 RID: 1448
	private GameObject sequence;

	// Token: 0x040005A9 RID: 1449
	private bool isRun;

	// Token: 0x040005AA RID: 1450
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x040005AB RID: 1451
	[Trigger]
	public Trigger Started = new Trigger();
}
