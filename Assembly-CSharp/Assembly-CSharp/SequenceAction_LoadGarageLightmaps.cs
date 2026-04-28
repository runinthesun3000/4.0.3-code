using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CF RID: 207
[MenuItem(Path = "Actions/Load Garage Lightmaps")]
public class SequenceAction_LoadGarageLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060005D4 RID: 1492 RVA: 0x00024248 File Offset: 0x00022448
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.LoadGarageLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x04000553 RID: 1363
	[Trigger]
	public Trigger Finished = new Trigger();
}
