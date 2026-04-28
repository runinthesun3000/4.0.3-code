using System;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class CarBrake : MonoBehaviour
{
	// Token: 0x060003BC RID: 956 RVA: 0x00016058 File Offset: 0x00014258
	public void CopyFrom(CarBrake fromData)
	{
		this._breakTorque = fromData._breakTorque;
		this._eBreakTorque = fromData._eBreakTorque;
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060003BD RID: 957 RVA: 0x00016074 File Offset: 0x00014274
	public float BrakeTorqueInNm
	{
		get
		{
			return this._breakTorque * 1.356f;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060003BE RID: 958 RVA: 0x00016084 File Offset: 0x00014284
	public float BrakeTorqueInLbFt
	{
		get
		{
			return this._breakTorque;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060003BF RID: 959 RVA: 0x0001608C File Offset: 0x0001428C
	public float EBrakeTorqueInNm
	{
		get
		{
			return this._eBreakTorque * 1.356f;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001609C File Offset: 0x0001429C
	public float EBrakeTorqueInLbFt
	{
		get
		{
			return this._eBreakTorque;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x000160A4 File Offset: 0x000142A4
	public float EBrakeMultiplierPercentageDecrease
	{
		get
		{
			return this._eBrakeMultiplierPercentageDecrease;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060003C2 RID: 962 RVA: 0x000160AC File Offset: 0x000142AC
	public float DriftGreenWindowPercentageIncrease
	{
		get
		{
			return this._driftGreenWindowPercentageIncrease;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x000160B4 File Offset: 0x000142B4
	public float DriftEBrakeDecPercentage
	{
		get
		{
			return this._driftEBrakeDecPercentage;
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060003C4 RID: 964 RVA: 0x000160BC File Offset: 0x000142BC
	public float LaunchBrakingForceDecPercentage
	{
		get
		{
			return this._launchBrakingForceDecPercentage;
		}
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x000160C4 File Offset: 0x000142C4
	public void UpgradeEBrakeMultiplier(float eBrakeMultiplierPercentageDecrease)
	{
		this._eBrakeMultiplierPercentageDecrease = eBrakeMultiplierPercentageDecrease;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x000160D0 File Offset: 0x000142D0
	public void UpgradeDriftGreenWindow(float driftGreenWindowPercentageIncrease)
	{
		this._driftGreenWindowPercentageIncrease = driftGreenWindowPercentageIncrease;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x000160DC File Offset: 0x000142DC
	public void UpgradeDriftEBrakeDecPercentage(float driftEBrakeDecPercentage)
	{
		this._driftEBrakeDecPercentage = driftEBrakeDecPercentage;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x000160E8 File Offset: 0x000142E8
	public void UpgradeLaunchBrakingForceDecPercentage(float launchBrakingForceDecPercentage)
	{
		this._launchBrakingForceDecPercentage = launchBrakingForceDecPercentage;
	}

	// Token: 0x04000340 RID: 832
	public float _breakTorque;

	// Token: 0x04000341 RID: 833
	public float _eBreakTorque;

	// Token: 0x04000342 RID: 834
	private float _eBrakeMultiplierPercentageDecrease;

	// Token: 0x04000343 RID: 835
	private float _driftGreenWindowPercentageIncrease;

	// Token: 0x04000344 RID: 836
	private float _driftEBrakeDecPercentage;

	// Token: 0x04000345 RID: 837
	private float _launchBrakingForceDecPercentage;
}
