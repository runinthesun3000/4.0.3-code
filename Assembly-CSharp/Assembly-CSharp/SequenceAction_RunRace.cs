using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EB RID: 235
[MenuItem(Path = "Actions/Run Race")]
public class SequenceAction_RunRace : EB.Sequence.Runtime.Action
{
	// Token: 0x06000624 RID: 1572 RVA: 0x00025FFC File Offset: 0x000241FC
	[Entry]
	public void Run()
	{
		string text = this._raceId.Value.ToString();
		Profile.Instance.CurrentRaceId = text;
		Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetClass(text), RaceDB.GetRaceMode(text), RaceDB.RACE_TYPE.DRAG);
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00026054 File Offset: 0x00024254
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		Profile.Instance.Save();
	}

	// Token: 0x040005A4 RID: 1444
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _raceId = Variable.Null;

	// Token: 0x040005A5 RID: 1445
	[Trigger]
	public Trigger RaceStarted = new Trigger();
}
