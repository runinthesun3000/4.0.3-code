using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000C8 RID: 200
[MenuItem(Path = "Actions/Hide On Map")]
public class SequenceAction_HideOnMap : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000587 RID: 1415 RVA: 0x000226EC File Offset: 0x000208EC
	[Entry]
	public void HideOnMap()
	{
		if (this.MapID == null)
		{
			Debug.LogError("MapID: " + this.MapID + " not found.", new object[0]);
		}
		else
		{
			MapManager.Instance.EnableMapID(this.MapID, false);
			if (MapManager.Instance != null)
			{
				MapManager.Instance.HideOnMap(this.MapID);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000525 RID: 1317
	[Property]
	public string MapID = string.Empty;

	// Token: 0x04000526 RID: 1318
	[Trigger]
	public Trigger Finished = new Trigger();
}
