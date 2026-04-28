using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200008E RID: 142
public class CarNOS : MonoBehaviour
{
	// Token: 0x0600045E RID: 1118 RVA: 0x00019290 File Offset: 0x00017490
	private void Start()
	{
		this.Initialize(false);
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x0001929C File Offset: 0x0001749C
	public void CopyFrom(CarNOS fromData)
	{
		this._torqueIncrease = fromData._torqueIncrease;
		this._NosDuration = fromData._NosDuration;
		this._superNosAdditionalTorqueIncrease = fromData._superNosAdditionalTorqueIncrease;
		this._superNosAdditionalDuration = fromData._superNosAdditionalDuration;
		this._NosGearRatio = fromData._NosGearRatio;
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x000192E8 File Offset: 0x000174E8
	public void SetAsAi()
	{
		this._isAI = true;
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06000461 RID: 1121 RVA: 0x000192F4 File Offset: 0x000174F4
	public float PerfectLaunchBoostIncPercentage
	{
		get
		{
			return this._perfectLaunchBoostIncPercentage;
		}
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x000192FC File Offset: 0x000174FC
	public void Initialize(bool doNotUseSuperNos = false)
	{
		this._doNotUseSuperNOS = doNotUseSuperNos;
		this._carTorque = Util.GetObject(base.gameObject.transform.parent.gameObject, "CarTorque", true).GetComponent<CarTorque>();
		this._carGear = Util.GetObject(base.gameObject.transform.parent.gameObject, "CarGear", true).GetComponent<CarGear>();
		this._carEngine = base.gameObject.transform.root.gameObject.GetComponentInChildren<CarEngine>();
		Transform transform = Util.GetObjectExactMatch(base.transform.root.gameObject, "NOS").transform;
		if (transform != null && transform.childCount != 0)
		{
			if (transform.GetChild(0) != null)
			{
				this._fx_nos1 = transform.GetChild(0).particleSystem;
				if (this._fx_nos1.GetComponent<PauseParticleSystem>() == null)
				{
					this._fx_nos1.gameObject.AddComponent<PauseParticleSystem>();
				}
			}
			if (transform.childCount > 1 && transform.GetChild(1) != null)
			{
				this._fx_nos2 = transform.GetChild(1).particleSystem;
				if (this._fx_nos2.GetComponent<PauseParticleSystem>() == null)
				{
					this._fx_nos2.gameObject.AddComponent<PauseParticleSystem>();
				}
			}
		}
		this._isAI = base.gameObject.transform.root.tag == "AI";
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00019484 File Offset: 0x00017684
	public bool HasNOS()
	{
		return this._nosDurationIncrease > 0f || this._torqueUpgradeIncrease > 0f || this.CanUseSuperNOS();
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x06000464 RID: 1124 RVA: 0x000194C0 File Offset: 0x000176C0
	public bool UsingNOS
	{
		get
		{
			return this._usingNOS || this._usingDoubleNOS;
		}
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x000194D8 File Offset: 0x000176D8
	private void Update()
	{
		if (this._carEngine != null && this._carEngine.EngineOn)
		{
			this.UpdateNOS(global::UnityEngine.Time.deltaTime);
			this.UpdateBoost(global::UnityEngine.Time.deltaTime);
			if (!this._usingNOS && !this._usingBoost && !this._usingDoubleNOS)
			{
				if (this._fx_nos1 != null && this._fx_nos1.isPlaying)
				{
					this._fx_nos1.Stop();
				}
				if (this._fx_nos2 != null && this._fx_nos2.isPlaying)
				{
					this._fx_nos2.Stop();
				}
			}
		}
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00019598 File Offset: 0x00017798
	public void UpdateNOS(float deltaTime)
	{
		if (!this._usingNOS && !this._usingDoubleNOS)
		{
			return;
		}
		if (this._usingNOS)
		{
			this._currentNosDuration += deltaTime;
		}
		if (this._usingDoubleNOS)
		{
			this._currentDoubleNosDuration += deltaTime;
		}
		if (this._usingNOS && this._currentNosDuration > this.GetTotalDuration())
		{
			this._usingNOS = false;
		}
		if (this._usingDoubleNOS && this._currentDoubleNosDuration > this.GetTotalDuration())
		{
			this._usingDoubleNOS = false;
		}
		if (!this._usingNOS && !this._usingDoubleNOS)
		{
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.NOS, 0f);
			this.ToggleEngineBrakingForce(true);
		}
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x00019664 File Offset: 0x00017864
	private void UpdateBoost(float deltaTime)
	{
		if (!this._usingBoost)
		{
			return;
		}
		if (!this._isAI)
		{
		}
		this._currentBoostDuration += deltaTime;
		if (this._currentBoostDuration > this._boostDuration)
		{
			this._usingBoost = false;
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.BOOST, 0f);
			this.ToggleEngineBrakingForce(true);
		}
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x000196C8 File Offset: 0x000178C8
	private void ToggleEngineBrakingForce(bool enable)
	{
		if (enable)
		{
			if (!this._usingBoost && !this.UsingNOS)
			{
				this._carTorque.ToggleEngineBrakingForce(true);
			}
		}
		else if (this._carGear.Gear == this._carGear._gearRatio.Length - 1)
		{
			this._carTorque.ToggleEngineBrakingForce(false);
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06000469 RID: 1129 RVA: 0x00019730 File Offset: 0x00017930
	public float NosPercentageUsed
	{
		get
		{
			return Mathf.Clamp01(this._currentNosDuration / this.GetTotalDuration());
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x0600046A RID: 1130 RVA: 0x00019744 File Offset: 0x00017944
	public float DoubleNosPercentageUsed
	{
		get
		{
			return Mathf.Clamp01(this._currentDoubleNosDuration / this.GetTotalDuration());
		}
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00019758 File Offset: 0x00017958
	public void ApplyNOS()
	{
		if (!this._usingNOS)
		{
			this._usingNOS = true;
			this._currentNosDuration = 0f;
			if (!this._usingDoubleNOS)
			{
				this.ApplyNosInternal();
			}
		}
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00019794 File Offset: 0x00017994
	public void ApplyDoubleNOS()
	{
		if (!this._usingDoubleNOS)
		{
			this._usingDoubleNOS = true;
			this._currentDoubleNosDuration = 0f;
			if (!this._usingNOS)
			{
				this.ApplyNosInternal();
			}
		}
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x000197D0 File Offset: 0x000179D0
	private void ApplyNosInternal()
	{
		bool flag = false;
		this._superNosTorque = 0f;
		this._superNosDuration = 0f;
		if (this.CanUseSuperNOS())
		{
			flag = true;
			this._superNosTorque = this._superNosAdditionalTorqueIncrease;
			this._superNosDuration = this._superNosAdditionalDuration;
			Profile.UseDlcItem(Profile.DLC_TYPE.SUPER_NOS);
		}
		float num = ((!flag && this._carGear.Gear < this._NosGearRatio.Length) ? this._NosGearRatio[this._carGear.Gear] : 1f);
		this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.NOS, (this._torqueIncrease + this._torqueUpgradeIncrease + this._superNosTorque) * num);
		this.ToggleEngineBrakingForce(false);
		if (this._fx_nos1 != null)
		{
			this._fx_nos1.Play();
		}
		if (this._fx_nos2 != null)
		{
			this._fx_nos2.Play();
		}
		if (base.transform.parent.root.name == "LOCATOR_PLAYER")
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnNitrous", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x000198FC File Offset: 0x00017AFC
	public void CancelNOS()
	{
		if (this.UsingNOS)
		{
			float totalDuration = this.GetTotalDuration();
			this._currentNosDuration = totalDuration;
			this._currentDoubleNosDuration = totalDuration;
		}
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x0001992C File Offset: 0x00017B2C
	public void ApplyBoost(float duration, float torqueIncrease)
	{
		if (!this._usingBoost)
		{
			this._usingBoost = true;
			this._currentBoostDuration = 0f;
			this._boostDuration = duration;
			this._carTorque.UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE.BOOST, torqueIncrease);
			this.ToggleEngineBrakingForce(false);
			if (this._fx_nos1 != null)
			{
				this._fx_nos1.Play();
			}
			if (this._fx_nos2 != null)
			{
				this._fx_nos2.Play();
			}
		}
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x000199AC File Offset: 0x00017BAC
	public void UpgradeNOS(float torqueUpgradeIncrease, float nosDurationIncrease)
	{
		this._torqueUpgradeIncrease = torqueUpgradeIncrease;
		this._nosDurationIncrease = nosDurationIncrease;
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x000199BC File Offset: 0x00017BBC
	public float GetTotalTorqueIncrease()
	{
		return this._torqueIncrease + this._torqueUpgradeIncrease;
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x000199CC File Offset: 0x00017BCC
	public float GetTotalDurationIncrease()
	{
		return this._NosDuration + this._nosDurationIncrease;
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x000199DC File Offset: 0x00017BDC
	public float GetTotalDuration()
	{
		return this._NosDuration + this._nosDurationIncrease + this._superNosDuration;
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x000199F4 File Offset: 0x00017BF4
	public void UpgradePerfectLaunchBoostIncPercentage(float perfectLaunchBoostIncPercentage)
	{
		this._perfectLaunchBoostIncPercentage = perfectLaunchBoostIncPercentage;
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x00019A00 File Offset: 0x00017C00
	public bool CanUseSuperNOS()
	{
		return Application.isPlaying && !this._isAI && ((global::EB.Time.Now >= Profile.Instance.GetBossPinkSlipExpiryTime(Profile.Instance.GetLastCompletedStoryClass()) && Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS)) || (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP && Profile.DlcItemOwned(Profile.DLC_TYPE.SUPER_NOS) && !this._doNotUseSuperNOS));
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x00019A7C File Offset: 0x00017C7C
	public bool CanUseDoubleNOS()
	{
		return Application.isPlaying && RaceManager.Instance.EnableDoubleNOS;
	}

	// Token: 0x040003C7 RID: 967
	public float _torqueIncrease = 150f;

	// Token: 0x040003C8 RID: 968
	public float _NosDuration = 2f;

	// Token: 0x040003C9 RID: 969
	public float _superNosAdditionalTorqueIncrease = 300f;

	// Token: 0x040003CA RID: 970
	public float _superNosAdditionalDuration = 5f;

	// Token: 0x040003CB RID: 971
	public float[] _NosGearRatio = new float[] { 1f, 1f, 1f, 1f, 1f, 1f, 1f };

	// Token: 0x040003CC RID: 972
	private float _torqueUpgradeIncrease;

	// Token: 0x040003CD RID: 973
	private float _nosDurationIncrease;

	// Token: 0x040003CE RID: 974
	private bool _usingNOS;

	// Token: 0x040003CF RID: 975
	private bool _usingDoubleNOS;

	// Token: 0x040003D0 RID: 976
	private float _currentNosDuration;

	// Token: 0x040003D1 RID: 977
	private float _currentDoubleNosDuration;

	// Token: 0x040003D2 RID: 978
	private bool _usingBoost;

	// Token: 0x040003D3 RID: 979
	private float _boostDuration;

	// Token: 0x040003D4 RID: 980
	private float _currentBoostDuration;

	// Token: 0x040003D5 RID: 981
	private float _perfectLaunchBoostIncPercentage;

	// Token: 0x040003D6 RID: 982
	private CarTorque _carTorque;

	// Token: 0x040003D7 RID: 983
	private CarGear _carGear;

	// Token: 0x040003D8 RID: 984
	private CarEngine _carEngine;

	// Token: 0x040003D9 RID: 985
	private ParticleSystem _fx_nos1;

	// Token: 0x040003DA RID: 986
	private ParticleSystem _fx_nos2;

	// Token: 0x040003DB RID: 987
	private float _superNosTorque;

	// Token: 0x040003DC RID: 988
	private float _superNosDuration;

	// Token: 0x040003DD RID: 989
	private bool _isAI;

	// Token: 0x040003DE RID: 990
	private bool _doNotUseSuperNOS;
}
