using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EE RID: 238
[MenuItem(Path = "Actions/Select Race")]
public class SequenceAction_SelectRace : EB.Sequence.Runtime.Action
{
	// Token: 0x0600062C RID: 1580 RVA: 0x00026278 File Offset: 0x00024478
	[Entry]
	public void Select()
	{
		Profile.Instance.CurrentRaceId = this._raceId;
		if (MapUI.Instance != null)
		{
			MapUI.Instance.UpdateRaceInfo(RaceDB.GetRaceDB(this._raceId));
		}
		Profile.Instance.CurrentMapId = this._mapId;
		if (UICameraController.Instance != null)
		{
			UICameraController.Instance.UpdateMapUI(MapManager.Instance.FindChild(Profile.Instance.CurrentMapId), this._updateCamera);
		}
		Profile.Instance.Save();
		this.Out.Invoke();
	}

	// Token: 0x040005AE RID: 1454
	[Property]
	public string _raceId = "e_story_01";

	// Token: 0x040005AF RID: 1455
	[Property]
	public string _mapId = "e_story_01";

	// Token: 0x040005B0 RID: 1456
	[Property]
	public bool _updateCamera = true;

	// Token: 0x040005B1 RID: 1457
	[Trigger]
	public Trigger Out = new Trigger();
}
