using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000119 RID: 281
[MenuItem(Path = "Actions/Track Generator")]
public class SequenceAction_TrackGenerator : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006A5 RID: 1701 RVA: 0x0002847C File Offset: 0x0002667C
	[Entry]
	public void GenerateTrack()
	{
		this._mainCamera = Camera.mainCamera;
		this._cameraStartPosition = this._mainCamera.transform.position;
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		foreach (string text in raceDB.trackCode.Split(new char[] { '&' }))
		{
			this._trackCodeList.Add(text);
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
		if (raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/environments/blocks/Warehouse_Interior_01"), this._locator.transform.position, this._locator.transform.rotation) as GameObject;
			float num = 0f;
			foreach (string text2 in this._trackCodeList)
			{
				if (text2.Contains("WRT"))
				{
					num += 85f;
					break;
				}
				if (text2.Contains("WLT"))
				{
					num += -85f;
					break;
				}
			}
			gameObject.transform.position = this._locator.transform.TransformPoint(new Vector3(num, 0f, 168f));
		}
		this.Activate();
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00028664 File Offset: 0x00026864
	[Entry]
	public void DestroyTrack()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("TrackPiece");
		foreach (GameObject gameObject in array)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._OnTrackDestroyed.Invoke();
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x000286A8 File Offset: 0x000268A8
	public override bool Update()
	{
		if (this._buildTrack && this._readyForNewTrackPiece)
		{
			if (global::UnityEngine.Time.realtimeSinceStartup > this._startTime + (float)this._index * this._waitTime)
			{
				this.BuildNextTrackPiece();
			}
		}
		else if (!this._trackComplete)
		{
			if (this._cameraProgress < 1f)
			{
				this._cameraProgress += global::UnityEngine.Time.deltaTime * 2f;
				Camera.mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._locator.transform.position.x, this._mainCamera.transform.position.y, this._locator.transform.position.z), this._cameraProgress);
			}
			else
			{
				this._readyForNewTrackPiece = true;
				this._cameraProgress = 0f;
			}
		}
		else if (this._trackComplete)
		{
			if (this._cameraProgress >= 1f)
			{
				this.FinishedBuildingTrack();
				return false;
			}
			this._cameraProgress += global::UnityEngine.Time.deltaTime;
			Camera.mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._cameraStartPosition.x, this._mainCamera.transform.position.y, this._cameraStartPosition.z), this._cameraProgress);
		}
		return true;
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x00028854 File Offset: 0x00026A54
	private void BuildNextTrackPiece()
	{
		bool flag = false;
		string text = this._trackCodeList[this._index];
		GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load(TrackDB.GetTrackPrefabPath(text)), this._locator.transform.position, this._locator.transform.rotation) as GameObject;
		TrackPieceData component = gameObject.GetComponent<TrackPieceData>();
		switch (component.PieceType)
		{
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_L90:
			this._locator = gameObject.GetComponent<TJunctionDrift>()._exitLocator.gameObject;
			if (this._index + 2 < this._trackCodeList.Count && this._trackCodeList[this._index + 1].Contains("M") && (this._trackCodeList[this._index + 2].Contains("RT") || this._trackCodeList[this._index + 2].Contains("LT")))
			{
			}
			goto IL_0303;
		case TrackPieceData.TRACK_PIECE_TYPE.TIRE_SPIKE:
		case TrackPieceData.TRACK_PIECE_TYPE.BOLLARD:
		case TrackPieceData.TRACK_PIECE_TYPE.FLIP_CAR:
		{
			global::EB.Debug.Log(component.PieceType + " TIME: " + this._heistGateTimeList[this._gateHeistList.Count], new object[0]);
			GateHeist component2 = gameObject.GetComponent<GateHeist>();
			component2.TimeToBeat = this._heistGateTimeList[this._gateHeistList.Count];
			component2.DistanceFromStartLine = this._totalTrackLength + component2.GateDistance;
			this._gateHeistList.Add(component2);
			this._locator = gameObject.transform.GetChild(0).gameObject;
			goto IL_0303;
		}
		}
		this._locator = gameObject.transform.GetChild(0).gameObject;
		if (flag)
		{
			Transform transform = gameObject.transform.FindChild("OnBlockEnter");
			if (transform != null)
			{
				transform.transform.position += -25f * transform.transform.forward;
				transform.gameObject.name = "OnBetweenDrift";
			}
		}
		else if (this._index + 1 < this._trackCodeList.Count)
		{
			string text2 = this._trackCodeList[this._index + 1];
			if (text2.Contains("LT") || text2.Contains("RT"))
			{
				Transform transform2 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform2 != null)
				{
					transform2.collider.enabled = false;
				}
			}
			else if (text2.Contains("FL"))
			{
				Transform transform3 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform3 != null)
				{
					transform3.gameObject.name = "OnHomestretch";
				}
			}
		}
		IL_0303:
		this._totalTrackLength += component.Length;
		this._index++;
		if (this._index >= this._trackCodeList.Count)
		{
			this._trackComplete = true;
			global::EB.Debug.Log("TOTAL TRACK LENGTH: " + this._totalTrackLength, new object[0]);
			global::EB.Debug.Log("4 LAPS LENGTH: " + this._totalTrackLength * 4f, new object[0]);
		}
		this._readyForNewTrackPiece = false;
		this._cameraProgress = 0f;
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00028BFC File Offset: 0x00026DFC
	private void FinishedBuildingTrack()
	{
		this._buildTrack = false;
		this._trackComplete = true;
		SequenceVariable_RaceTrack.RaceTrackInfo raceTrackInfo = new SequenceVariable_RaceTrack.RaceTrackInfo();
		raceTrackInfo._heistGateTimeList = this._heistGateTimeList;
		raceTrackInfo._totalTrackLength = this._totalTrackLength;
		this.RaceTrackInfo.Value = raceTrackInfo;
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
		this._OnTrackGenerated.Invoke();
	}

	// Token: 0x0400063A RID: 1594
	private const char TRACK_INFO_DLIMITER = '&';

	// Token: 0x0400063B RID: 1595
	[Property]
	public string startLocatorTarget;

	// Token: 0x0400063C RID: 1596
	[Variable(ExpectedType = typeof(SequenceVariable_RaceTrack.RaceTrackInfo))]
	public Variable RaceTrackInfo = Variable.Null;

	// Token: 0x0400063D RID: 1597
	[Trigger]
	public Trigger _OnTrackGenerated = new Trigger();

	// Token: 0x0400063E RID: 1598
	[Trigger]
	public Trigger _OnTrackDestroyed = new Trigger();

	// Token: 0x0400063F RID: 1599
	private List<string> _trackCodeList = new List<string>();

	// Token: 0x04000640 RID: 1600
	private List<float> _heistGateTimeList;

	// Token: 0x04000641 RID: 1601
	private List<float> _heistGateDistanceList;

	// Token: 0x04000642 RID: 1602
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x04000643 RID: 1603
	private GameObject _startLocatorObj;

	// Token: 0x04000644 RID: 1604
	private float _totalTrackLength;

	// Token: 0x04000645 RID: 1605
	private GameObject _playerLocator;

	// Token: 0x04000646 RID: 1606
	private GameObject _aiLocator;

	// Token: 0x04000647 RID: 1607
	private bool _buildTrack;

	// Token: 0x04000648 RID: 1608
	private bool _trackComplete;

	// Token: 0x04000649 RID: 1609
	private float _startTime;

	// Token: 0x0400064A RID: 1610
	private float _waitTime = 0.25f;

	// Token: 0x0400064B RID: 1611
	private GameObject _locator;

	// Token: 0x0400064C RID: 1612
	private int _index;

	// Token: 0x0400064D RID: 1613
	private bool _readyForNewTrackPiece = true;

	// Token: 0x0400064E RID: 1614
	private float _cameraProgress;

	// Token: 0x0400064F RID: 1615
	private Vector3 _cameraStartPosition;

	// Token: 0x04000650 RID: 1616
	private Camera _mainCamera;
}
