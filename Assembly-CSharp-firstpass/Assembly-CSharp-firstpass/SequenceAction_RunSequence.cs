using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000ED RID: 237
[MenuItem(Path = "Actions/Run Sequence")]
public class SequenceAction_RunSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000749 RID: 1865 RVA: 0x00024CD8 File Offset: 0x00022ED8
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.sequenceName);
		if (@object != null)
		{
			this.sequence = global::UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject;
			this.sequence.name = @object.name;
			if (GameObject.Find("Sequences") == null)
			{
				new GameObject("Sequences");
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
			global::EB.Debug.LogError("Unable to find sequence " + this.sequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00024DCC File Offset: 0x00022FCC
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000471 RID: 1137
	[Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x04000472 RID: 1138
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x04000473 RID: 1139
	private GameObject sequence;

	// Token: 0x04000474 RID: 1140
	private bool isRun;

	// Token: 0x04000475 RID: 1141
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x04000476 RID: 1142
	[Trigger]
	public Trigger Started = new Trigger();
}
