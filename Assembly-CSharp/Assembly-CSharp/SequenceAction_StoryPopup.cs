using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Actions/Story Popup")]
public class SequenceAction_StoryPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x06000660 RID: 1632 RVA: 0x000273D8 File Offset: 0x000255D8
	[Entry]
	public void ShowStoryPopup()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (this._popupType == 0)
		{
			if (raceDB.popupStartRace.Equals(string.Empty))
			{
				Event.Activate(null, "OnStartRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
				return;
			}
		}
		else if (raceDB.popupEndRace.Equals(string.Empty))
		{
			Event.Activate(null, "OnEndRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
			return;
		}
		ScreenManager.Instance.OpenPopup("StoryPopupUI", true);
	}

	// Token: 0x040005F4 RID: 1524
	[Property(MapTo = typeof(SequenceAction_StoryPopup.STORY_POPUP_TYPE))]
	public int _popupType;

	// Token: 0x02000104 RID: 260
	private enum STORY_POPUP_TYPE
	{
		// Token: 0x040005F6 RID: 1526
		START_RACE,
		// Token: 0x040005F7 RID: 1527
		END_RACE
	}
}
