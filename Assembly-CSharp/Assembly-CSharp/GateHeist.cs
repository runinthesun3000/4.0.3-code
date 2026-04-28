using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000235 RID: 565
public class GateHeist : MonoBehaviour
{
	// Token: 0x06000F01 RID: 3841 RVA: 0x00058DB8 File Offset: 0x00056FB8
	private void Start()
	{
		this.SetupLocalPlayer();
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			this._distanceBetweenFlipCarAndTrigger = Mathf.Abs(this._flipCar.transform.localPosition.z - Util.GetObjectExactMatch(base.gameObject, "OnFlipCarFail").transform.localPosition.z);
			this._timeToStartDriving = this._distanceBetweenFlipCarAndTrigger / this._speed;
			global::EB.Sequence.Component.Activate(null, "OnFlipCarSequenceStart", typeof(SequenceEvent_GameEvent));
		}
		this._checkPoint = Util.GetObjectExactMatch(base.gameObject, "Checkpoint");
		this._checkPointText = Util.GetObjectExactMatch(this._checkPoint, "seconds_lbl").GetComponent<UILabel>();
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("_TintColor"));
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			this._originalColors.Add(uilabel.gameObject, uilabel.color);
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000F02 RID: 3842 RVA: 0x00058F2C File Offset: 0x0005712C
	public float GateDistance
	{
		get
		{
			return this._gateDistance;
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000F04 RID: 3844 RVA: 0x00058F40 File Offset: 0x00057140
	// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00058F34 File Offset: 0x00057134
	public float TimeToBeat
	{
		get
		{
			return this._timeToBeat;
		}
		set
		{
			this._timeToBeat = value;
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00058F54 File Offset: 0x00057154
	// (set) Token: 0x06000F05 RID: 3845 RVA: 0x00058F48 File Offset: 0x00057148
	public float DistanceFromStartLine
	{
		get
		{
			return this._distanceFromStartLine;
		}
		set
		{
			this._distanceFromStartLine = value;
		}
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x00058F5C File Offset: 0x0005715C
	public void ActivateSecurity()
	{
		if (!this._carHasReachedOnGateStartTrigger)
		{
			this.PlayGateAnimation();
		}
		if (this._currentState == GateHeist.GateState.WAITING)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x00058F84 File Offset: 0x00057184
	public void OnStraightaway()
	{
		this._onStraightaway = true;
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x00058F90 File Offset: 0x00057190
	public void OnGateOver(GameObject gameObject)
	{
		if (gameObject.transform.root.tag != "Player" || this._localPlayerController == null)
		{
			return;
		}
		if (!this._localPlayerController.GetComponent<CarEngine>().EngineOn)
		{
			return;
		}
		if (this.failClose)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		else if (this.failSuccessClose)
		{
			this._timeDifference = 0.5f;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateOver", typeof(SequenceEvent_GameEvent));
		if (DebugSettings.InSimulation)
		{
			DebugSettings.GateTimeString += string.Format("{0:0.00}, ", gameObject.transform.parent.GetComponent<PlayerController>().TotalRaceTime);
		}
		if (this._currentState == GateHeist.GateState.WAITING || this._currentState == GateHeist.GateState.SUCCESS)
		{
			if (this._timeDifference > 0f)
			{
				this._timeDifference = -0.001f;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.SUCCESS;
			this.SendHudMessage(this._timeDifference.ToString("0.000") + "s EARLY!", Color.green, 2f);
			if (this._timeDifference < -1f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccess", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			else if (this._timeDifference < 0f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccessClose", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
		}
		else if (this._currentState == GateHeist.GateState.FAIL)
		{
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
			AchievementManager.AddHeistLost(this._gateType);
		}
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x000591DC File Offset: 0x000573DC
	public void OnCheckWin(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag == "Player" && this._currentState != GateHeist.GateState.OVER)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			if (num2 > this._timeDifference)
			{
				this._currentState = GateHeist.GateState.SUCCESS;
				return;
			}
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Actual time: ",
				this._localPlayerController.TotalRaceTime,
				" --- Adding: ",
				num2
			}), new object[0]);
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(this._gateType);
			this._currentState = GateHeist.GateState.OVER;
			this.EverythingRed();
			this._checkPointText.text = "0.000";
			global::EB.Sequence.Component.Activate(base.gameObject, "OnCheckWin", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0005938C File Offset: 0x0005758C
	public void OnGateCleared(GameObject gameObject)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x000593A8 File Offset: 0x000575A8
	public void OnGateStart(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag != "Player")
		{
			return;
		}
		this._carHasReachedOnGateStartTrigger = true;
		if (this.failEarly)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		if (this._currentState == GateHeist.GateState.FAIL)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailEarly", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateStart", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x00059500 File Offset: 0x00057700
	private void SetupLocalPlayer()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._localPlayerController = gameObject.GetComponentInChildren<PlayerController>();
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x00059524 File Offset: 0x00057724
	private void PlayGateAnimation()
	{
		if (!this._animsPlayed && this._gateType != GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.gameObject.name == "bollards_anim")
				{
					if (animation["bollards_activate_01"] != null)
					{
						animation["bollards_activate_01"].speed = 1f;
					}
					else
					{
						global::EB.Debug.LogError("BOLLARDS NO LONGER CONTAIN ANIMATION: bollards_activate_01", new object[0]);
					}
				}
				animation.Play();
			}
			this._animsPlayed = true;
		}
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x000595D4 File Offset: 0x000577D4
	private IEnumerator DisplayText(string text, Color color)
	{
		this._displayingText = true;
		this.SendHudMessage(text, color, 1f);
		yield return new WaitForSeconds(1f);
		this._displayingText = false;
		yield break;
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x0005960C File Offset: 0x0005780C
	private void SendHudMessage(string message, Color color, float duration)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = new SequenceEvent_HudMessage.HudMessageSETarget(message, color, duration);
		global::EB.Sequence.Component.Activate(base.gameObject, hudMessageSETarget, typeof(SequenceEvent_HudMessage));
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x00059638 File Offset: 0x00057838
	private void FlipCarStart()
	{
		this._flipCarDriveInStartTime = global::UnityEngine.Time.time;
		this._flipCarDriveInEndTime = global::UnityEngine.Time.time + 2f;
		this._flipCarDriveInAnimStarted = true;
		Util.GetObjectExactMatch(this._flipCar, "Model").animation["flipcar_driving_in"].speed = 1f;
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x00059694 File Offset: 0x00057894
	private void OnFlipCarEnter(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarEnter", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x000596D0 File Offset: 0x000578D0
	private void OnFlipCarSuccess(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player" && !this._failedFlipCar && !this._flipCarSuccess)
		{
			if (this._timeDifference >= 0f)
			{
				this._failedFlipCar = true;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
				global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
			}
			else
			{
				this._flipCarSuccess = true;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarSuccess", typeof(SequenceEvent_GameEvent));
				global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			}
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00059794 File Offset: 0x00057994
	public void OnFlipCarFail(GameObject collisionObject)
	{
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00059798 File Offset: 0x00057998
	public void OnFlipCarCollision(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			RaceManager.Instance.FlipCarFail = true;
			this._failedFlipCar = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarCollision", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(GateHeist.HEIST_GATE_TYPE.FLIP_CAR);
		}
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x00059808 File Offset: 0x00057A08
	public void OnFlipCarPlaySound(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player" && this._failedFlipCar)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarPlaySound", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x00059850 File Offset: 0x00057A50
	public void Update()
	{
		if (this._localPlayerController == null)
		{
			this.SetupLocalPlayer();
			return;
		}
		if (this._overrideCheckpointTime)
		{
			return;
		}
		if (!this._everythingRed && !this._everythingGreen && this._currentState != GateHeist.GateState.SUCCESS && this._currentState != GateHeist.GateState.OVER)
		{
			this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
			this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
		}
		if (-this._timeDifference <= 0f)
		{
			if (!this._everythingRed && !this._everythingGreen)
			{
				this.EverythingRed();
				this.ActivateSecurity();
			}
		}
		else if (-this._timeDifference < 3f && !this._blink)
		{
			base.StartCoroutine("Blink");
		}
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._timeDifference > -this._timeToStartDriving - 2f && this._onStraightaway && !this._flipCarDriveInAnimStarted && !this._driving)
		{
			this.FlipCarStart();
		}
		else if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._flipCarDriveInAnimStarted && global::UnityEngine.Time.time > this._flipCarDriveInEndTime)
		{
			this._driving = true;
		}
		if (this._driving)
		{
			if (this._flipCarSuccess)
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed * Tuning.Instance.FlipCarSuccessSpeedMultiplier));
			}
			else
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed));
			}
		}
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x00059A50 File Offset: 0x00057C50
	private IEnumerator Blink()
	{
		this._blink = true;
		Color originalColorLine = new Color(1f, 0.274509817f, 0f, 0.274509817f);
		Color originalColorGlow = new Color(1f, 0.4f, 0f, 0.274509817f);
		while (this._blink)
		{
			foreach (MeshRenderer r in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r != null)
				{
					if (r.name == "street_glow")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
					else if (r.name == "gate_line")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
			foreach (MeshRenderer r2 in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r2 != null)
				{
					if (r2.name == "street_glow")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
					else if (r2.name == "gate_line")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x00059A6C File Offset: 0x00057C6C
	private void EverythingReset()
	{
		this._everythingRed = false;
		this._everythingGreen = false;
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				renderer.material.SetColor("_TintColor", (Color)this._originalColors[renderer.gameObject]);
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			uilabel.color = (Color)this._originalColors[uilabel.gameObject];
		}
		this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
		this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00059B84 File Offset: 0x00057D84
	private void EverythingRed()
	{
		if (!this._everythingRed)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(1f, 0f, 0f, 0.274509817f);
			this._everythingRed = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.red;
			}
		}
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00059C58 File Offset: 0x00057E58
	private void EverythingGreen()
	{
		if (!this._everythingGreen)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(0f, 1f, 0f, 0.274509817f);
			this._everythingGreen = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.green;
			}
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x00059D2C File Offset: 0x00057F2C
	private void ForceCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, false));
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00059D48 File Offset: 0x00057F48
	private void ForcePauseCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, true));
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00059D64 File Offset: 0x00057F64
	private IEnumerator OverrideCheckpointTime(float setTime, bool paused)
	{
		this._overrideCheckpointTime = true;
		float startTime = global::UnityEngine.Time.time;
		float displayedTime = setTime;
		while (this._overrideCheckpointTime)
		{
			if (!paused)
			{
				displayedTime = setTime - (global::UnityEngine.Time.time - startTime);
				displayedTime = Mathf.Clamp(displayedTime, 0f, 100f);
			}
			this._checkPointText.text = displayedTime.ToString("0.000");
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x00059D9C File Offset: 0x00057F9C
	private void ForcePlayAnimation()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Play();
		}
		this.EverythingRed();
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00059DDC File Offset: 0x00057FDC
	private void ForceReset()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Stop();
		}
		base.StopCoroutine("OverrideCheckpointTime");
		this._overrideCheckpointTime = false;
		this.EverythingReset();
	}

	// Token: 0x04000DE0 RID: 3552
	public bool failEarly;

	// Token: 0x04000DE1 RID: 3553
	public bool failClose;

	// Token: 0x04000DE2 RID: 3554
	public bool failSuccessClose;

	// Token: 0x04000DE3 RID: 3555
	public GateHeist.HEIST_GATE_TYPE _gateType;

	// Token: 0x04000DE4 RID: 3556
	public GameObject _gateObject;

	// Token: 0x04000DE5 RID: 3557
	public GameObject _flipCar;

	// Token: 0x04000DE6 RID: 3558
	public float _gateDistance;

	// Token: 0x04000DE7 RID: 3559
	private float _distanceFromStartLine;

	// Token: 0x04000DE8 RID: 3560
	public float _timeToBeat;

	// Token: 0x04000DE9 RID: 3561
	private float _timeDifference;

	// Token: 0x04000DEA RID: 3562
	private GateHeist.GateState _currentState;

	// Token: 0x04000DEB RID: 3563
	private bool _animsPlayed;

	// Token: 0x04000DEC RID: 3564
	private bool _displayingText;

	// Token: 0x04000DED RID: 3565
	private bool _driving;

	// Token: 0x04000DEE RID: 3566
	private bool _flipCarDriveInAnimStarted;

	// Token: 0x04000DEF RID: 3567
	private float _flipCarDriveInStartTime;

	// Token: 0x04000DF0 RID: 3568
	private float _flipCarDriveInEndTime = 999f;

	// Token: 0x04000DF1 RID: 3569
	private float _speed = 44.44f;

	// Token: 0x04000DF2 RID: 3570
	private float _distanceBetweenFlipCarAndTrigger;

	// Token: 0x04000DF3 RID: 3571
	private float _timeToStartDriving;

	// Token: 0x04000DF4 RID: 3572
	private bool _failedFlipCar;

	// Token: 0x04000DF5 RID: 3573
	private bool _flipCarSuccess;

	// Token: 0x04000DF6 RID: 3574
	private bool _carHasReachedOnGateStartTrigger;

	// Token: 0x04000DF7 RID: 3575
	private PlayerController _localPlayerController;

	// Token: 0x04000DF8 RID: 3576
	private GameObject _checkPoint;

	// Token: 0x04000DF9 RID: 3577
	private UILabel _checkPointText;

	// Token: 0x04000DFA RID: 3578
	private bool _blink;

	// Token: 0x04000DFB RID: 3579
	private bool _everythingRed;

	// Token: 0x04000DFC RID: 3580
	private bool _everythingGreen;

	// Token: 0x04000DFD RID: 3581
	private bool _overrideCheckpointTime;

	// Token: 0x04000DFE RID: 3582
	private bool _onStraightaway;

	// Token: 0x04000DFF RID: 3583
	private Hashtable _originalColors = new Hashtable();

	// Token: 0x02000236 RID: 566
	public enum HEIST_GATE_TYPE
	{
		// Token: 0x04000E01 RID: 3585
		TIRE_SPIKE,
		// Token: 0x04000E02 RID: 3586
		BOLLARD,
		// Token: 0x04000E03 RID: 3587
		FLIP_CAR
	}

	// Token: 0x02000237 RID: 567
	public enum GateState
	{
		// Token: 0x04000E05 RID: 3589
		WAITING,
		// Token: 0x04000E06 RID: 3590
		FAIL,
		// Token: 0x04000E07 RID: 3591
		SUCCESS,
		// Token: 0x04000E08 RID: 3592
		OVER
	}
}
