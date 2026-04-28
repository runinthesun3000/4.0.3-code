using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001B5 RID: 437
public class MapDBObject : MonoBehaviour
{
	// Token: 0x06000A82 RID: 2690 RVA: 0x00041590 File Offset: 0x0003F790
	private void Awake()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (mapInfo.mapId.Contains("\r"))
			{
				global::EB.Debug.LogWarning("bad character in mapId", new object[0]);
				mapInfo.mapId = RaceDB.SanitizeRaceId(mapInfo.mapId);
			}
		}
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x00041628 File Offset: 0x0003F828
	public void RefreshMapInfo()
	{
		List<MapDBObject.MapInfo> list = new List<MapDBObject.MapInfo>(this._mapInfoList);
		this.positions.Clear();
		int count = this._mapInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			this.positions.Add(this._mapInfoList[0].mapId, this._mapInfoList[0].mapElement.transform.rotation);
			this.RemoveMapInfo(this._mapInfoList[0]);
		}
		foreach (MapDBObject.MapInfo mapInfo in list)
		{
			this.AddMapInfo(mapInfo);
		}
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x00041710 File Offset: 0x0003F910
	public bool AddMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		int hash = mapInfoTmp.Hash;
		if (!this.DBContainsKey(hash))
		{
			GameObject gameObject = (GameObject)Assets.Load("Map/MapElement");
			global::EB.Debug.LogIf(gameObject == null, "MapDBObject: Didnt load MapElement", new object[0]);
			GameObject gameObject2;
			if (this.positions.ContainsKey(mapInfoTmp.mapId))
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, (Quaternion)this.positions[mapInfoTmp.mapId]);
			}
			else
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, Quaternion.identity);
			}
			global::EB.Debug.LogIf(gameObject2 == null, "MapDBObject: mapElement didnt instantiate!", new object[0]);
			gameObject2.GetComponent<MapElement>()._mapId = mapInfoTmp.mapId;
			gameObject2.transform.parent = base.transform;
			gameObject2.name = mapInfoTmp.mapId;
			gameObject2.GetComponent<MapElement>().CountsForProgress = mapInfoTmp.countsForProgress;
			mapInfoTmp.mapElement = gameObject2;
			this._mapInfoList.Add(mapInfoTmp);
			this.UpdateIcon(mapInfoTmp.icon, mapInfoTmp.mapId);
			return true;
		}
		return false;
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x00041834 File Offset: 0x0003FA34
	public bool RemoveMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		bool flag;
		try
		{
			int hash = mapInfoTmp.Hash;
			global::UnityEngine.Object.Destroy(this.GetMapInfoByHash(hash).mapElement);
			this._mapInfoList.Remove(mapInfoTmp);
			flag = true;
		}
		catch
		{
			global::EB.Debug.LogError("Trying to Remove MapInfo which is not in the DB", new object[0]);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x000418AC File Offset: 0x0003FAAC
	public void UpdateIcon(GameObject icon, string mId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mId);
		global::EB.Debug.LogIf(!this.DBContainsKey(num), "Trying to update an ICON on a MapInfo which doesnt Exist!", new object[0]);
		MapDBObject.MapInfo mapInfoByHash = this.GetMapInfoByHash(num);
		if (mapInfoByHash == null)
		{
			global::EB.Debug.LogError(mId, new object[0]);
		}
		global::EB.Debug.LogIf(mapInfoByHash.mapElement.transform.childCount > 1, "Map Element can have only 1 child. Do not add children manually!", new object[0]);
		foreach (object obj in mapInfoByHash.mapElement.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		if (icon == null)
		{
			icon = (GameObject)Assets.Load("Map/MapSphere");
			global::EB.Debug.LogIf(icon == null, "Couldn't find prefab for default Icon Map/MapSphere", new object[0]);
			mapInfoByHash.icon = icon;
		}
		GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(icon, mapInfoByHash.mapElement.transform.position, Quaternion.identity);
		global::EB.Debug.LogIf(gameObject == null, "Icon in MapDBObject is null", new object[0]);
		gameObject.transform.parent = mapInfoByHash.mapElement.transform;
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x00041A14 File Offset: 0x0003FC14
	public MapDBObject.MapInfo GetMapInfo(string mapId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mapId);
		return this.GetMapInfoByHash(num);
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x00041A30 File Offset: 0x0003FC30
	public MapDBObject.MapInfo GetMapInfoByHash(int hash)
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (hash == mapInfo.Hash)
			{
				return mapInfo;
			}
		}
		return null;
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x00041AA8 File Offset: 0x0003FCA8
	public bool DBContainsKey(int hash)
	{
		return this.GetMapInfoByHash(hash) != null;
	}

	// Token: 0x04000A74 RID: 2676
	private const string _mapElementPath = "Map/MapElement";

	// Token: 0x04000A75 RID: 2677
	private Hashtable positions = new Hashtable();

	// Token: 0x04000A76 RID: 2678
	[HideInInspector]
	public List<MapDBObject.MapInfo> _mapInfoList = new List<MapDBObject.MapInfo>();

	// Token: 0x020001B6 RID: 438
	[global::EB.Serializable]
	[global::System.Serializable]
	public enum RaceType
	{
		// Token: 0x04000A78 RID: 2680
		Ladder,
		// Token: 0x04000A79 RID: 2681
		Story,
		// Token: 0x04000A7A RID: 2682
		Challenge,
		// Token: 0x04000A7B RID: 2683
		LimitedTime,
		// Token: 0x04000A7C RID: 2684
		DailyRace,
		// Token: 0x04000A7D RID: 2685
		Manufacturer,
		// Token: 0x04000A7E RID: 2686
		K_UNKNOWN,
		// Token: 0x04000A7F RID: 2687
		OnlineRace,
		// Token: 0x04000A80 RID: 2688
		NonRaceExternalLink,
		// Token: 0x04000A81 RID: 2689
		TestTrack,
		// Token: 0x04000A82 RID: 2690
		RaceWars,
		// Token: 0x04000A83 RID: 2691
		Underground
	}

	// Token: 0x020001B7 RID: 439
	[global::EB.Serializable]
	[global::System.Serializable]
	public class MapInfo
	{
		// Token: 0x06000A8A RID: 2698 RVA: 0x00041AB8 File Offset: 0x0003FCB8
		public MapInfo()
		{
			this.Init();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00041AC8 File Offset: 0x0003FCC8
		public void Init()
		{
			this.mapId = string.Empty;
			this.description = string.Empty;
			this.coordinates = Vector3.zero;
			this.raceType = MapDBObject.RaceType.K_UNKNOWN;
			this.raceIDList = new List<string>();
			this._hash = 0;
			this._unparsedRaceList = "\n";
			this.countsForProgress = true;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00041B24 File Offset: 0x0003FD24
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = MapDBObject.MapInfo.CalculateHash(this.mapId);
				}
				return this._hash;
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00041B54 File Offset: 0x0003FD54
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00041B5C File Offset: 0x0003FD5C
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00041B6C File Offset: 0x0003FD6C
		public void ResetMapId()
		{
			this.mapId = string.Empty;
			this._hash = 0;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00041B80 File Offset: 0x0003FD80
		public static int CalculateHash(string id)
		{
			return global::EB.Hash.StringHash(id);
		}

		// Token: 0x04000A84 RID: 2692
		public string mapId;

		// Token: 0x04000A85 RID: 2693
		public string description;

		// Token: 0x04000A86 RID: 2694
		public Vector3 coordinates;

		// Token: 0x04000A87 RID: 2695
		public GameObject icon;

		// Token: 0x04000A88 RID: 2696
		public MapDBObject.RaceType raceType;

		// Token: 0x04000A89 RID: 2697
		public List<string> raceIDList;

		// Token: 0x04000A8A RID: 2698
		public bool countsForProgress;

		// Token: 0x04000A8B RID: 2699
		public GameObject mapElement;

		// Token: 0x04000A8C RID: 2700
		[SerializeField]
		private int _hash;

		// Token: 0x04000A8D RID: 2701
		[SerializeField]
		public string _unparsedRaceList;
	}
}
