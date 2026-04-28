using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D2 RID: 210
[MenuItem(Path = "Actions/Load Track Lightmaps")]
public class SequenceAction_LoadTrackLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060005DB RID: 1499 RVA: 0x000242F0 File Offset: 0x000224F0
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.ResetLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x04000559 RID: 1369
	[Trigger]
	public Trigger Finished = new Trigger();
}
