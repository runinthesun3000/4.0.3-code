using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000191 RID: 401
public class LaunchController : MonoBehaviour
{
	// Token: 0x17000138 RID: 312
	// (get) Token: 0x0600089A RID: 2202 RVA: 0x00034458 File Offset: 0x00032658
	// (set) Token: 0x0600089B RID: 2203 RVA: 0x00034460 File Offset: 0x00032660
	public UserSettings.DIFFICULTY Difficulty { get; set; }

	// Token: 0x0600089C RID: 2204 RVA: 0x0003446C File Offset: 0x0003266C
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		this._playerController = base.gameObject.GetComponent<PlayerController>();
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x0600089D RID: 2205 RVA: 0x000344AC File Offset: 0x000326AC
	public bool Skidding
	{
		get
		{
			return this._skidding;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x0600089E RID: 2206 RVA: 0x000344B4 File Offset: 0x000326B4
	// (set) Token: 0x0600089F RID: 2207 RVA: 0x000344BC File Offset: 0x000326BC
	public bool CountdownStarted
	{
		get
		{
			return this._countdownStarted;
		}
		set
		{
			this._countdownStarted = value;
		}
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x000344C8 File Offset: 0x000326C8
	public bool Launch(float countDownTime)
	{
		if (this._launched)
		{
			return false;
		}
		if (this._carEngine.Gear != 0)
		{
			return false;
		}
		if (!this._countdownStarted)
		{
			return false;
		}
		this._carEngine.ShiftUp();
		this._carEngine.ForceToggleSkidding(true);
		this._carEngine.ToggleAdditionalBrakingForce(false);
		if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.EARLY;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GOOD;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GREAT;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.PERFECT;
			this._carEngine.ForceToggleSkidding(false);
			if (this._playerController.IsAI && (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG || RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				global::EB.Debug.Log("CHECKING IF I'M IN THE LIST", new object[0]);
				char[] array = new char[] { '&' };
				string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array2)
				{
					global::EB.Debug.Log("Checking Name: " + text, new object[0]);
					if (this._playerController.GetComponent<CarData>().FriendlyName.Equals(text) && (this._playerController.name.ToLower().Contains("ff6") || this._playerController.name.ToLower().Contains("ff4")))
					{
						global::EB.Debug.Log("Found name: " + text, new object[0]);
						AiDragDriver component = this._playerController.GetComponent<AiDragDriver>();
						if (component.Difficulty == UserSettings.DIFFICULTY.EXPERT)
						{
							global::EB.Sequence.Component.Activate(null, "PlayWheelieAnimationAI", typeof(SequenceEvent_GameEvent));
						}
					}
				}
			}
		}
		else
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;
			this._carEngine.ForceToggleSkidding(false);
			this._carEngine.StartRace(2f, this._carEngine.PerfectShiftRPM);
		}
		global::EB.Sequence.Component.Activate(null, "OnPlayerCarLaunched", typeof(SequenceEvent_GameEvent));
		this._launched = true;
		if (!this._playerController.IsAI && this._raceStarted)
		{
			global::EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
		return true;
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00034760 File Offset: 0x00032960
	public void StartRace()
	{
		this._raceStarted = true;
		switch (this._playerController.StartShiftQuality)
		{
		case PlayerController.START_SHIFT_QUALITY.EARLY:
		case PlayerController.START_SHIFT_QUALITY.GOOD:
		case PlayerController.START_SHIFT_QUALITY.GREAT:
			this._timeToStopSkidding = PlayerController.GetTotalSkiddingTime(this._playerController.StartShiftQuality);
			this._skidding = true;
			this._carEngine.ForceToggleSkidding(true);
			this._carEngine.ToggleAdditionalBrakingForce(true);
			break;
		case PlayerController.START_SHIFT_QUALITY.PERFECT:
			this._carEngine.ForceToggleSkidding(false);
			if (this.Difficulty == UserSettings.DIFFICULTY.EXPERT || !this._playerController.IsAI)
			{
				int carClass = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
				this._carEngine.CarNOS.ApplyBoost(Tuning.Instance.PerfectLaunchBoostDuration, Tuning.Instance.PerfectLaunchBoostTorque[carClass] + Tuning.Instance.PerfectLaunchBoostTorque[carClass] * this._carEngine.CarNOS.PerfectLaunchBoostIncPercentage);
			}
			break;
		case PlayerController.START_SHIFT_QUALITY.LATE:
			this._carEngine.ForceToggleSkidding(false);
			break;
		}
		if (!this._playerController.IsAI && this._carEngine.Gear > 0)
		{
			global::EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x000348A4 File Offset: 0x00032AA4
	public void UpdateCountdown(float remainingTime)
	{
		if (!this._playerController.IsAI)
		{
			return;
		}
		switch (this.Difficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.EASY:
			if (remainingTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
			{
				this.Launch(remainingTime);
			}
			break;
		}
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x0003494C File Offset: 0x00032B4C
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (!this._raceStarted && this._countdownStarted)
		{
			if ((float)this._carEngine.Gear > 0f)
			{
				this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			}
			else
			{
				if (this._carEngine.RPM > this._carEngine.CarTorque.PerfectShiftRPM(0))
				{
					this._rpmOscillating = true;
				}
				if (this._rpmOscillating)
				{
					this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
				else
				{
					this._carEngine.RevEngine(200f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
			}
		}
		if (this._raceStarted && this.Skidding)
		{
			this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			if (this._playerController.TotalRaceTime >= this._timeToStopSkidding)
			{
				this._skidding = false;
				this._carEngine.ForceToggleSkidding(false);
			}
			else
			{
				float num = 1f - this._playerController.TotalRaceTime / this._timeToStopSkidding;
				this._carEngine.AdditionalBrakingForceMultiplier = num - num * this._carEngine.CarBrake.LaunchBrakingForceDecPercentage;
			}
		}
		if (this._raceStarted && this._carEngine.Gear == 0)
		{
			this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
		}
	}

	// Token: 0x04000855 RID: 2133
	private CarEngine _carEngine;

	// Token: 0x04000856 RID: 2134
	private CarController _carController;

	// Token: 0x04000857 RID: 2135
	private PlayerController _playerController;

	// Token: 0x04000858 RID: 2136
	private float _timeToStopSkidding;

	// Token: 0x04000859 RID: 2137
	private bool _skidding;

	// Token: 0x0400085A RID: 2138
	private bool _countdownStarted;

	// Token: 0x0400085B RID: 2139
	private bool _raceStarted;

	// Token: 0x0400085C RID: 2140
	private bool _rpmOscillating;

	// Token: 0x0400085D RID: 2141
	private bool _launched;
}
