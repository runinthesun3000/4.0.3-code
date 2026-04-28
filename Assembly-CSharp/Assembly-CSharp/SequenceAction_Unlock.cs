using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000125 RID: 293
[MenuItem(Path = "Actions/Unlock")]
public class SequenceAction_Unlock : EB.Sequence.Runtime.Action
{
	// Token: 0x060006CD RID: 1741 RVA: 0x000294A8 File Offset: 0x000276A8
	[Entry]
	public void Unlock()
	{
		switch (this._lockType)
		{
		case 0:
			if (!string.IsNullOrEmpty(this.prefabName))
			{
				UnlocksManager.Instance.Unlock(this.prefabName);
			}
			break;
		case 2:
			foreach (string text in this.Unlocks)
			{
				UnlocksManager.Instance.Unlock(text);
			}
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x0400066F RID: 1647
	[Property(MapTo = typeof(SequenceAction_Unlock.LockType))]
	public int _lockType;

	// Token: 0x04000670 RID: 1648
	[Property(Description = "prefab to unlock (vehicles, visual upgrades)")]
	public string prefabName;

	// Token: 0x04000671 RID: 1649
	[Property]
	public string[] Unlocks = new string[0];

	// Token: 0x04000672 RID: 1650
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x02000126 RID: 294
	public enum LockType
	{
		// Token: 0x04000674 RID: 1652
		VEHICLE,
		// Token: 0x04000675 RID: 1653
		PART,
		// Token: 0x04000676 RID: 1654
		MISC
	}
}
