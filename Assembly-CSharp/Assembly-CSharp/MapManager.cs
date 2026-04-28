using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public class MapManager : MonoBehaviour, IProfileListenerInterface
{
	// Token: 0x170001AD RID: 429
	// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00041C98 File Offset: 0x0003FE98
	public static MapManager Instance
	{
		get
		{
			return MapManager._instance;
		}
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x00041CA0 File Offset: 0x0003FEA0
	private void Awake()
	{
		this._mapDB = base.GetComponent<MapDBObject>();
		MapManager._instance = this;
		this._regions = base.gameObject.GetComponentsInChildren<MapRegion>(true);
		this._panLimits = new Bounds(Vector3.zero, Vector3.one);
		Profile.Instance.RegisterListener(this);
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x00041CF4 File Offset: 0x0003FEF4
	private void OnDestroy()
	{
		Profile.Instance.UnregisterListener(this);
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x00041D04 File Offset: 0x0003FF04
	private void Start()
	{
		if (Application.isPlaying)
		{
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (this.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00041DA0 File Offset: 0x0003FFA0
	public static MapManager.Class GetRaceClassFromCarClass(CarClass.CAR_CLASS carClass)
	{
		return (MapManager.Class)(carClass + 1);
	}

	// Token: 0x06000A9F RID: 2719 RVA: 0x00041DA8 File Offset: 0x0003FFA8
	public static CarClass.CAR_CLASS GetCarClassFromRaceClass(MapManager.Class raceClass)
	{
		return (CarClass.CAR_CLASS)(raceClass - 1);
	}

	// Token: 0x06000AA0 RID: 2720 RVA: 0x00041DB0 File Offset: 0x0003FFB0
	public void Reset()
	{
		this._mapIds.Clear();
	}

	// Token: 0x06000AA1 RID: 2721 RVA: 0x00041DC0 File Offset: 0x0003FFC0
	public bool IsUnlocked(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return true;
		case MapManager.Class.TWO:
			return Profile.Instance.IsRaceWon("e_story_09");
		case MapManager.Class.THREE:
			return Profile.Instance.IsRaceWon("d_story_09");
		case MapManager.Class.FOUR:
			return Profile.Instance.IsRaceWon("c_story_09");
		case MapManager.Class.FIVE:
			return Profile.Instance.IsRaceWon("b_story_09");
		case MapManager.Class.SIX:
			return Profile.Instance.IsRaceWon("a_story_09");
		default:
			return false;
		}
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00041E48 File Offset: 0x00040048
	public bool IsUnlocked(CarClass.CAR_CLASS carClass)
	{
		return this.IsUnlocked(MapManager.GetRaceClassFromCarClass(carClass));
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00041E58 File Offset: 0x00040058
	public void ShowMap(bool show)
	{
		global::EB.Debug.Log("SHOWING MAP: " + show, new object[0]);
		if (show)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class1Unlocked", typeof(SequenceEvent_GameEvent));
			if (this.IsUnlocked(MapManager.Class.TWO))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class2Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.THREE))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class3Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.FOUR))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class4Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.FIVE))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class5Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.SIX))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class6Unlocked", typeof(SequenceEvent_GameEvent));
			}
		}
		if (show)
		{
			foreach (Renderer renderer in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer.enabled = true;
			}
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (this.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
		else
		{
			foreach (Renderer renderer2 in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer2.enabled = false;
			}
			foreach (MapDBObject.MapInfo mapInfo2 in this._mapDB._mapInfoList)
			{
				this.HideOnMap(mapInfo2.mapId);
			}
		}
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x000420B4 File Offset: 0x000402B4
	public Color GetColorFromClass(MapManager.Class theClass)
	{
		Color color = Color.white;
		switch (theClass)
		{
		case MapManager.Class.ZERO:
			color = this.ComingSoon;
			break;
		case MapManager.Class.ONE:
			color = Tuning.Instance.TierColors[0];
			break;
		case MapManager.Class.TWO:
			color = Tuning.Instance.TierColors[1];
			break;
		case MapManager.Class.THREE:
			color = Tuning.Instance.TierColors[2];
			break;
		case MapManager.Class.FOUR:
			color = Tuning.Instance.TierColors[3];
			break;
		case MapManager.Class.FIVE:
			color = Tuning.Instance.TierColors[4];
			break;
		case MapManager.Class.SIX:
			color = Tuning.Instance.TierColors[5];
			break;
		case MapManager.Class.SPECIAL:
			color = this.Special;
			break;
		}
		return color;
	}

	// Token: 0x170001AE RID: 430
	// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x000421B0 File Offset: 0x000403B0
	// (set) Token: 0x06000AA6 RID: 2726 RVA: 0x000421B8 File Offset: 0x000403B8
	public string SelectedMapId
	{
		get
		{
			return MapManager._selectedMapId;
		}
		set
		{
			MapManager._selectedMapId = value;
		}
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x000421C0 File Offset: 0x000403C0
	public MapDBObject MapDB
	{
		get
		{
			return this._mapDB;
		}
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x000421C8 File Offset: 0x000403C8
	public MapElement FindChild(string mapid)
	{
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapid);
		if (mapInfo == null)
		{
			return null;
		}
		return mapInfo.mapElement.GetComponent<MapElement>();
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x000421F8 File Offset: 0x000403F8
	public void ShowOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		if (this.IsMapIDEnabled(mapId))
		{
			MapManager._instance.BroadcastMessage("EnableMapElement", mapId);
		}
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x00042234 File Offset: 0x00040434
	public void HideOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		MapManager._instance.BroadcastMessage("DisableMapElement", mapId, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00042270 File Offset: 0x00040470
	public MapDBObject.MapInfo SelectedMapInfo
	{
		get
		{
			if (string.IsNullOrEmpty(MapManager._selectedMapId))
			{
				return null;
			}
			return this._mapDB.GetMapInfo(MapManager._selectedMapId);
		}
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x00042294 File Offset: 0x00040494
	public void LerpRegionColors(bool zoomingOut, float time)
	{
		foreach (MapRegion mapRegion in this._regions)
		{
			mapRegion.LerpColor(zoomingOut, time);
		}
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x000422C8 File Offset: 0x000404C8
	public bool IsMapIDComplete(string mapID)
	{
		if (RaceDB.GetRaceMode(mapID) == RaceDB.RACE_MODE.LADDER)
		{
			if (string.IsNullOrEmpty(mapID))
			{
				return false;
			}
			MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapID);
			if (mapInfo != null && mapInfo.raceIDList.Count > 0)
			{
				string text = mapInfo.raceIDList[mapInfo.raceIDList.Count - 1];
				if (Profile.Instance.IsRaceWon(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x00042340 File Offset: 0x00040540
	public bool IsSeriesCompleted(RaceDB.RaceData selectedRace)
	{
		if (selectedRace == null)
		{
			return false;
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.LADDER || selectedRace.raceMode == RaceDB.RACE_MODE.STORY)
		{
			List<string> raceIds = RaceDB.GetRaceIds(selectedRace.raceClass, selectedRace.raceMode);
			foreach (string text in raceIds)
			{
				if (selectedRace.raceMode == RaceDB.RACE_MODE.LADDER)
				{
					if (text.Contains(selectedRace.RaceType.ToString().ToLower()) && !Profile.Instance.IsRaceWon(text))
					{
						return false;
					}
					if (text.Contains("z_ladder_racewars") && !Profile.Instance.IsRaceWon(text))
					{
						return false;
					}
				}
				else if (!Profile.Instance.IsRaceWon(text))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x00042458 File Offset: 0x00040658
	public void ShowIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (this.IsMapIDEnabled(mapInfo.mapId))
			{
				this.ShowOnMap(mapInfo.mapId);
			}
			else
			{
				this.HideOnMap(mapInfo.mapId);
			}
		}
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x000424EC File Offset: 0x000406EC
	public void HideIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			this.HideOnMap(mapInfo.mapId);
		}
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0004255C File Offset: 0x0004075C
	public static string GetClassPrefix(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return "e";
		case MapManager.Class.TWO:
			return "d";
		case MapManager.Class.THREE:
			return "c";
		case MapManager.Class.FOUR:
			return "b";
		case MapManager.Class.FIVE:
			return "a";
		case MapManager.Class.SIX:
			return "z";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x000425BC File Offset: 0x000407BC
	public static string GetMapId(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType = RaceDB.RACE_TYPE.DRAG)
	{
		switch (raceMode)
		{
		case RaceDB.RACE_MODE.LADDER:
			if (raceClass == MapManager.Class.SIX)
			{
				return "z_ladder_racewars_01";
			}
			return MapManager.GetClassPrefix(raceClass) + "_" + ((raceType != RaceDB.RACE_TYPE.DRAG) ? "drift" : "drag") + "_ladder_01";
		case RaceDB.RACE_MODE.DAILY:
			return MapManager.GetClassPrefix(raceClass) + "_daily_race_01";
		case RaceDB.RACE_MODE.CHALLENGE:
			if (raceType == RaceDB.RACE_TYPE.DRAG)
			{
				return MapManager.GetClassPrefix(raceClass) + "_drag_challenge_01";
			}
			if (raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				return MapManager.GetClassPrefix(raceClass) + "_drift_challenge_01";
			}
			global::EB.Debug.LogError(string.Concat(new object[] { "There is no map id for raceMode: ", raceMode, " -RaceType: ", raceType }), new object[0]);
			return null;
		case RaceDB.RACE_MODE.STORY:
		{
			MapManager.Class @class = raceClass;
			if (raceClass == MapManager.Class.SIX || raceClass == MapManager.Class.SPECIAL)
			{
				@class = MapManager.Class.FIVE;
			}
			else if (raceClass == MapManager.Class.ZERO)
			{
				@class = MapManager.Class.ONE;
			}
			return MapManager.GetClassPrefix(@class) + "_story_01";
		}
		case RaceDB.RACE_MODE.BOSS_PINK_SLIP:
			return MapManager.GetClassPrefix(raceClass) + "_boss_pink_slip_01";
		case RaceDB.RACE_MODE.ONLINE:
			return MapManager.GetClassPrefix(raceClass) + "_online_01";
		case RaceDB.RACE_MODE.RACE_WARS:
			return MapManager.GetClassPrefix(raceClass) + "_racewars_01";
		case RaceDB.RACE_MODE.TEST_TRACK:
			return MapManager.GetClassPrefix(raceClass) + "_trial_" + raceClass;
		case RaceDB.RACE_MODE.UNDERGROUND:
			return MapManager.GetClassPrefix(raceClass) + "_underground";
		}
		global::EB.Debug.LogError("MapId couldn't be found for raceClass: " + raceClass.ToString(), new object[0]);
		return null;
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x0004275C File Offset: 0x0004095C
	public static MapManager.Class GetClass(string mapId)
	{
		if (mapId.StartsWith("z_"))
		{
			return MapManager.Class.SIX;
		}
		if (mapId.StartsWith("a_"))
		{
			return MapManager.Class.FIVE;
		}
		if (mapId.StartsWith("b_"))
		{
			return MapManager.Class.FOUR;
		}
		if (mapId.StartsWith("c_"))
		{
			return MapManager.Class.THREE;
		}
		if (mapId.StartsWith("d_"))
		{
			return MapManager.Class.TWO;
		}
		if (mapId.StartsWith("e_"))
		{
			return MapManager.Class.ONE;
		}
		if (mapId.StartsWith("s_"))
		{
			return MapManager.Class.SPECIAL;
		}
		return MapManager.Class.ZERO;
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x000427E8 File Offset: 0x000409E8
	public int GetRaceIndex(string raceID)
	{
		MapManager.Class @class = RaceDB.GetClass(raceID);
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(raceID);
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(raceID).RaceType;
		string mapId = MapManager.GetMapId(@class, raceMode, raceType);
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapId);
		if (mapInfo == null)
		{
			return -1;
		}
		return mapInfo.raceIDList.FindIndex((string id) => id.TrimEnd(new char[] { '\r' }) == raceID);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00042870 File Offset: 0x00040A70
	public int GetMapRaceCount(string mapID)
	{
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapID);
		if (mapInfo == null)
		{
			return 0;
		}
		return mapInfo.raceIDList.Count;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x000428A0 File Offset: 0x00040AA0
	public void CalculateMapBounds()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (this.IsMapIDEnabled(mapInfo.mapId))
			{
				Bounds bounds = new Bounds(mapInfo.coordinates, Vector3.one * Tuning.Instance.MapExtentBuffer);
				this._panLimits.Encapsulate(bounds);
			}
		}
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00042944 File Offset: 0x00040B44
	public Bounds GetMapBounds()
	{
		return this._panLimits;
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x0004294C File Offset: 0x00040B4C
	public void ToggleOnlineRaceIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "online"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x00042998 File Offset: 0x00040B98
	public void ToggleTestTrackIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "runway"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x000429E4 File Offset: 0x00040BE4
	public void EnableMapID(string mapID, bool isEnabled)
	{
		this._mapIds[mapID] = isEnabled;
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x000429F8 File Offset: 0x00040BF8
	public bool IsMapIDEnabled(string mapID)
	{
		if (mapID.Contains("daily_race"))
		{
			return DailyRaceManager.Instance.ShowDailyRaceIcon(mapID) && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.Contains("_trial_"))
		{
			return TournamentManager.Instance.ShowTestTrack() && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.ToLower().Contains("online"))
		{
			return this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
		}
		if (!mapID.ToLower().Contains("racewars"))
		{
			return this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
		}
		if (mapID.ToLower().Contains("ladder"))
		{
			return Profile.Instance.IsRaceWon("a_story_09");
		}
		return !(RaceWarsManager.Instance == null) && RaceWarsManager.Instance.RaceWarsOn && Profile.Instance.IsRaceWon("e_story_06") && this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
	}

	// Token: 0x04000A91 RID: 2705
	private static MapManager _instance;

	// Token: 0x04000A92 RID: 2706
	public GameObject MapModel;

	// Token: 0x04000A93 RID: 2707
	public Color ComingSoon;

	// Token: 0x04000A94 RID: 2708
	public Color Neutral;

	// Token: 0x04000A95 RID: 2709
	public Color Special;

	// Token: 0x04000A96 RID: 2710
	public float LockedAlpha = 0.1f;

	// Token: 0x04000A97 RID: 2711
	public float UnlockedAlpha = 0.5f;

	// Token: 0x04000A98 RID: 2712
	private MapDBObject _mapDB;

	// Token: 0x04000A99 RID: 2713
	private bool _inputEnabled = true;

	// Token: 0x04000A9A RID: 2714
	private static string _selectedMapId = string.Empty;

	// Token: 0x04000A9B RID: 2715
	private MapRegion[] _regions;

	// Token: 0x04000A9C RID: 2716
	private Bounds _panLimits;

	// Token: 0x04000A9D RID: 2717
	private Hashtable _mapIds = new Hashtable();

	// Token: 0x020001BA RID: 442
	public enum Class
	{
		// Token: 0x04000A9F RID: 2719
		ZERO,
		// Token: 0x04000AA0 RID: 2720
		ONE,
		// Token: 0x04000AA1 RID: 2721
		TWO,
		// Token: 0x04000AA2 RID: 2722
		THREE,
		// Token: 0x04000AA3 RID: 2723
		FOUR,
		// Token: 0x04000AA4 RID: 2724
		FIVE,
		// Token: 0x04000AA5 RID: 2725
		SIX,
		// Token: 0x04000AA6 RID: 2726
		SPECIAL
	}
}
