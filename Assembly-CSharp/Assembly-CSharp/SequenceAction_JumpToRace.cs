using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000CA RID: 202
[MenuItem(Path = "Actions/Jump To Race")]
public class SequenceAction_JumpToRace : EB.Sequence.Runtime.Action
{
	// Token: 0x060005C7 RID: 1479 RVA: 0x00023DB0 File Offset: 0x00021FB0
	[Entry]
	public void Run()
	{
		if (DebugSettings.DemoRaceType != DebugSettings.DEBUG_SETTING_NONE)
		{
			this.StartDemoRace();
			return;
		}
		if (Setup.Instance.RestartRace)
		{
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				this.StartBossPinkSlip.Invoke();
			}
			else
			{
				this.StartRace();
				this.RaceStarted.Invoke();
			}
			return;
		}
		if (Profile.Instance.LastCompletedTutorialId >= 17 && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		string tutorialRaceId = TutorialManager.GetTutorialRaceId(Profile.Instance.GetNextTutorialId());
		if (tutorialRaceId.Equals(string.Empty) && !Setup.Instance.RestartRace)
		{
			this.CannotStartRace.Invoke();
			return;
		}
		Profile.Instance.CurrentRaceId = tutorialRaceId;
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00023E9C File Offset: 0x0002209C
	private void StartRace()
	{
		ScreenManager.Instance.ClearPersistentScreens();
		ScreenManager.Instance.CloseAllScreens();
		Camera.mainCamera.transform.position = new Vector3(Camera.mainCamera.transform.position.x, 400f, Camera.mainCamera.transform.position.z);
		Camera.mainCamera.transform.eulerAngles = new Vector3(90f, -90f, 0f);
		EB.Sequence.Runtime.Event.Activate(null, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
		Profile.Instance.Save();
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00023F48 File Offset: 0x00022148
	private void StartDemoRace()
	{
		switch (DebugSettings.DemoRaceType)
		{
		case 0:
			if (this.DemoJumpToDragRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDragRaceID;
			break;
		case 1:
			if (this.DemoJumpToDriftRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			Profile.Instance.CurrentRaceId = this.DemoJumpToDriftRaceID;
			break;
		case 2:
			if (this.DemoJumpToHeistRaceID.Equals(string.Empty))
			{
				this.CannotStartRace.Invoke();
				return;
			}
			if (DebugSettings.DemoHeistId == 1)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID;
			}
			else if (DebugSettings.DemoHeistId == 2)
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_02;
			}
			else
			{
				Profile.Instance.CurrentRaceId = this.DemoJumpToHeistRaceID_03;
			}
			break;
		default:
			this.CannotStartRace.Invoke();
			return;
		}
		this.StartRace();
		this.RaceStarted.Invoke();
	}

	// Token: 0x04000544 RID: 1348
	[Property]
	public string DemoJumpToDragRaceID = string.Empty;

	// Token: 0x04000545 RID: 1349
	[Property]
	public string DemoJumpToDriftRaceID = string.Empty;

	// Token: 0x04000546 RID: 1350
	[Property]
	public string DemoJumpToHeistRaceID = string.Empty;

	// Token: 0x04000547 RID: 1351
	[Property]
	public string DemoJumpToHeistRaceID_02 = string.Empty;

	// Token: 0x04000548 RID: 1352
	[Property]
	public string DemoJumpToHeistRaceID_03 = string.Empty;

	// Token: 0x04000549 RID: 1353
	[Trigger]
	public Trigger RaceStarted = new Trigger();

	// Token: 0x0400054A RID: 1354
	[Trigger]
	public Trigger CannotStartRace = new Trigger();

	// Token: 0x0400054B RID: 1355
	[Trigger]
	public Trigger StartBossPinkSlip = new Trigger();
}
