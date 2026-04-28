using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001A7 RID: 423
public class TrackGenerator : MonoBehaviour
{
	// Token: 0x060009B5 RID: 2485 RVA: 0x000386B0 File Offset: 0x000368B0
	public void Start()
	{
		RaceManager.Instance.TrackGenerator = this;
		DirectorInformation.Paused = false;
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB != null && raceDB.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP && raceDB.RaceType != RaceDB.RACE_TYPE.LAP)
		{
			foreach (TrackPieceData trackPieceData in this._trackPieces)
			{
				if (trackPieceData.gameObject != null)
				{
					GameObject @object = Util.GetObject(trackPieceData.gameObject, "VFX");
					if (@object != null)
					{
						bool flag = raceDB.RaceType != RaceDB.RACE_TYPE.HEIST;
						foreach (object obj in @object.transform)
						{
							Transform transform = (Transform)obj;
							if (transform.name.Contains("crowd"))
							{
								Util.SetActiveRecursive(transform.gameObject, flag);
							}
						}
					}
				}
			}
		}
		this._heistGateTimeList = new List<float>(raceDB.heistGateTimes);
		this._startLocatorObj = GameObject.Find(this.startLocatorTarget);
		if (this._startLocatorObj == null)
		{
			this._startLocatorObj = new GameObject();
		}
		this._startTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._buildTrack = true;
		this._locator = this._startLocatorObj;
		if (this._otherObjectsThatNeedLightmaps.Length > 0)
		{
			foreach (GameObject gameObject in this._otherObjectsThatNeedLightmaps)
			{
				LightmapController.Instance.GetLightmapsFor(gameObject);
			}
		}
		this._totalTrackLength = 0f;
		this._totalTrackLengthAI = 0f;
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x000388C4 File Offset: 0x00036AC4
	public void OnDestroy()
	{
		RaceManager.Instance.TrackGenerator = null;
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x000388D4 File Offset: 0x00036AD4
	public void SetupAllTrackPieces()
	{
		this.InstantiateTrackCurves();
		this.SetUpNextTrackPiece();
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x000388E4 File Offset: 0x00036AE4
	public void DestroyTrack()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("TrackPiece");
		foreach (GameObject gameObject in array)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackDestroyed", typeof(SequenceEvent_GameEvent));
		GameObject.Find("DC").camera.GetComponent<BlockCull>().TrackUnloaded();
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00038950 File Offset: 0x00036B50
	private void InstantiateTrackCurves()
	{
		if (this._cornerAnimationCurves != null)
		{
			return;
		}
		global::EB.Debug.Log("INSTANTIATING TRACK CURVES", new object[0]);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/environments/Misc/CornerCurves")) as GameObject;
		this._cornerAnimationCurves = gameObject.GetComponent<CornerAnimationCurves>();
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x000389A0 File Offset: 0x00036BA0
	private void SetUpNextTrackPiece()
	{
		bool flag = false;
		TrackPieceData trackPieceData = this._trackPieces[this._index];
		GameObject gameObject = trackPieceData.gameObject;
		switch (trackPieceData.PieceType)
		{
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_L90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R180:
		{
			TJunctionDrift component = gameObject.GetComponent<TJunctionDrift>();
			component.CornerCurves = this._cornerAnimationCurves;
			this._locator = component._exitLocator.gameObject;
			if (this._index + 2 >= this._trackPieces.Count || !this._trackPieces[this._index + 1].gameObject.name.ToLower().Contains("middle") || this._trackPieces[this._index + 2].gameObject.name.ToLower().Contains("turn"))
			{
			}
			bool flag2 = true;
			for (int i = this._index + 1; i < this._trackPieces.Count; i++)
			{
				if (this._trackPieces[i].gameObject.name.ToLower().Contains("turn") || this._trackPieces[i].gameObject.name.ToLower().Contains("180"))
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				component.IsLastCorner = true;
			}
			goto IL_03B7;
		}
		case TrackPieceData.TRACK_PIECE_TYPE.TIRE_SPIKE:
		case TrackPieceData.TRACK_PIECE_TYPE.BOLLARD:
		case TrackPieceData.TRACK_PIECE_TYPE.FLIP_CAR:
		{
			global::EB.Debug.Log(trackPieceData.PieceType + " TIME: " + this._heistGateTimeList[this._gateHeistList.Count], new object[0]);
			GateHeist component2 = gameObject.GetComponent<GateHeist>();
			component2.TimeToBeat = this._heistGateTimeList[this._gateHeistList.Count];
			component2.DistanceFromStartLine = this._totalTrackLength + component2.GateDistance;
			this._gateHeistList.Add(component2);
			this._locator = gameObject.transform.GetChild(0).gameObject;
			goto IL_03B7;
		}
		}
		if (gameObject.transform.GetChildCount() > 0)
		{
			this._locator = gameObject.transform.GetChild(0).gameObject;
		}
		else
		{
			global::EB.Debug.LogError("Missing locator on block " + gameObject.name, new object[0]);
		}
		if (flag)
		{
			Transform transform = gameObject.transform.FindChild("OnBlockEnter");
			if (transform != null)
			{
				transform.transform.position += -25f * transform.transform.forward;
				transform.gameObject.name = "OnBetweenDrift";
			}
		}
		else if (this._index + 1 < this._trackPieces.Count)
		{
			string text = this._trackPieces[this._index + 1].gameObject.name.ToLower();
			if (text.Contains("turn"))
			{
				Transform transform2 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform2 != null)
				{
					transform2.collider.enabled = false;
				}
			}
			else if (text.Contains("finish"))
			{
				Transform transform3 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform3 != null)
				{
					transform3.gameObject.name = "OnHomestretch";
					transform3.transform.Translate(new Vector3(0f, 0f, 30f));
				}
			}
		}
		IL_03B7:
		this._totalTrackLength += trackPieceData.Length;
		this._totalTrackLengthAI += trackPieceData.AILength;
		this._index++;
		GameObject.Find("DC").camera.GetComponent<BlockCull>().AddBlock(gameObject);
		if (this._index >= this._trackPieces.Count)
		{
			this.FinishedSettingUpTrack();
		}
		else
		{
			this.SetUpNextTrackPiece();
		}
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x00038DDC File Offset: 0x00036FDC
	private void FinishedSettingUpTrack()
	{
		this._buildTrack = false;
		this._trackComplete = true;
		SequenceVariable_RaceTrack.RaceTrackInfo raceTrackInfo = new SequenceVariable_RaceTrack.RaceTrackInfo();
		raceTrackInfo._heistGateTimeList = this._heistGateTimeList;
		raceTrackInfo._totalTrackLength = this._totalTrackLength;
		raceTrackInfo._totalTrackLengthAI = this._totalTrackLengthAI;
		this._playerLocator = GameObject.Find("LOCATOR_PLAYER");
		this._aiLocator = GameObject.Find("LOCATOR_AI");
		this._playerLocator.transform.parent = this._startLocatorObj.transform;
		this._playerLocator.transform.localPosition = new Vector3(2.2f, 0f, -2.1f);
		this._playerLocator.transform.parent = null;
		this._playerLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		this._aiLocator.transform.parent = this._startLocatorObj.transform;
		this._aiLocator.transform.localPosition = new Vector3(-1f, 0f, -2.1f);
		this._aiLocator.transform.parent = null;
		this._aiLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		RaceManager.Instance.RaceTrackInfo = raceTrackInfo;
		RaceManager.Instance.GateHeistList = this._gateHeistList;
		RaceManager.Instance.RaceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		global::EB.Debug.Log("PLAYER TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLength, new object[0]);
		global::EB.Debug.Log("AI TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI, new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackGenerated", typeof(SequenceEvent_GameEvent));
		GameObject.Find("DC").camera.GetComponent<BlockCull>().WorldLoaded();
		GameObject.Find("DC").camera.GetComponent<PartitionCull>().WorldLoaded();
	}

	// Token: 0x04000916 RID: 2326
	public List<TrackPieceData> _trackPieces = new List<TrackPieceData>();

	// Token: 0x04000917 RID: 2327
	public string startLocatorTarget;

	// Token: 0x04000918 RID: 2328
	public GameObject[] _otherObjectsThatNeedLightmaps;

	// Token: 0x04000919 RID: 2329
	private List<float> _heistGateTimeList;

	// Token: 0x0400091A RID: 2330
	private List<float> _heistGateDistanceList;

	// Token: 0x0400091B RID: 2331
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x0400091C RID: 2332
	private GameObject _startLocatorObj;

	// Token: 0x0400091D RID: 2333
	private float _totalTrackLength;

	// Token: 0x0400091E RID: 2334
	private float _totalTrackLengthAI;

	// Token: 0x0400091F RID: 2335
	private GameObject _playerLocator;

	// Token: 0x04000920 RID: 2336
	private GameObject _aiLocator;

	// Token: 0x04000921 RID: 2337
	private bool _buildTrack;

	// Token: 0x04000922 RID: 2338
	private bool _trackComplete;

	// Token: 0x04000923 RID: 2339
	private float _startTime;

	// Token: 0x04000924 RID: 2340
	private float _waitTime = 0.25f;

	// Token: 0x04000925 RID: 2341
	private GameObject _locator;

	// Token: 0x04000926 RID: 2342
	private int _index;

	// Token: 0x04000927 RID: 2343
	private bool _readyForNewTrackPiece = true;

	// Token: 0x04000928 RID: 2344
	private float _cameraProgress;

	// Token: 0x04000929 RID: 2345
	private CornerAnimationCurves _cornerAnimationCurves;
}
