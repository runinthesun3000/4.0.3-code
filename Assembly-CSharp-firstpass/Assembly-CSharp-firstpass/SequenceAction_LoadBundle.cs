using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E7 RID: 231
[MenuItem(Path = "Actions/Load Bundle")]
public class SequenceAction_LoadBundle : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000735 RID: 1845 RVA: 0x000246A4 File Offset: 0x000228A4
	[Entry]
	public void Load()
	{
		Assets.LoadBundle(this.BundleName);
		this.Activate();
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x000246BC File Offset: 0x000228BC
	public override bool Update()
	{
		if (!Assets.IsBundleLoaded(this.BundleName))
		{
			return true;
		}
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x04000457 RID: 1111
	[Property]
	public string BundleName = string.Empty;

	// Token: 0x04000458 RID: 1112
	[Trigger]
	public Trigger Finished = new Trigger();
}
