using System;
using EB;
using UnityEngine;

// Token: 0x02000096 RID: 150
public class CarWeight : MonoBehaviour
{
	// Token: 0x060004A7 RID: 1191 RVA: 0x0001A448 File Offset: 0x00018648
	private void Start()
	{
		this._wheelBase = this._cgToFrontAxleDistance + this._cgToRearAxleDistance;
		this._frontEquilibriumWeightRatio = this._cgToFrontAxleDistance / (this._cgToFrontAxleDistance + this._cgToRearAxleDistance);
		this._rearEquilibriumWeightRatio = 1f - this._frontEquilibriumWeightRatio;
		this.VerifyWheelSpecs();
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x0001A49C File Offset: 0x0001869C
	public void CopyFrom(CarWeight fromData)
	{
		this._mass = fromData._mass;
		this._cgToFrontAxleDistance = fromData._cgToFrontAxleDistance;
		this._cgToRearAxleDistance = fromData._cgToRearAxleDistance;
		this._cgHeight = fromData._cgHeight;
		this._maxPitchWeightShiftAngle = fromData._maxPitchWeightShiftAngle;
		this._maxRollWeightShiftAngle = fromData._maxRollWeightShiftAngle;
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001A4F4 File Offset: 0x000186F4
	public float CGToFrontWheelDistance
	{
		get
		{
			return this._cgToFrontAxleDistance;
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001A4FC File Offset: 0x000186FC
	public float CGToRearWheelDistance
	{
		get
		{
			return this._cgToRearAxleDistance;
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060004AB RID: 1195 RVA: 0x0001A504 File Offset: 0x00018704
	public float WheelBase
	{
		get
		{
			return this._wheelBase;
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x0001A50C File Offset: 0x0001870C
	public float TotalWeightInKg
	{
		get
		{
			return this._mass - this._massDecrease;
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060004AD RID: 1197 RVA: 0x0001A51C File Offset: 0x0001871C
	public float TotalWeightInPlb
	{
		get
		{
			return this.TotalWeightInKg * 2.20462251f;
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001A52C File Offset: 0x0001872C
	public float StockWeightInKg
	{
		get
		{
			return this._mass;
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060004AF RID: 1199 RVA: 0x0001A534 File Offset: 0x00018734
	public float WeightDecreaseInKg
	{
		get
		{
			return this._massDecrease;
		}
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0001A53C File Offset: 0x0001873C
	public void GetPitchWeightInKg(float acceleration, ref float frontWeight, ref float rearWeight)
	{
		this.GetPitchWeightInKg(acceleration, ref frontWeight, ref rearWeight, false);
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001A548 File Offset: 0x00018748
	public void GetPitchWeightInKg(float acceleration, ref float frontWeight, ref float rearWeight, bool clampNegWeightToZero)
	{
		float num = 1f / (this._cgToRearAxleDistance + this._cgToFrontAxleDistance);
		frontWeight = this._cgToFrontAxleDistance * num * this.TotalWeightInKg - this._cgHeight * num * this.TotalWeightInKg * acceleration;
		rearWeight = this._cgToRearAxleDistance * num * this.TotalWeightInKg + this._cgHeight * num * this.TotalWeightInKg * acceleration;
		if (clampNegWeightToZero && frontWeight < 0f)
		{
			frontWeight = 0f;
		}
		if (clampNegWeightToZero && rearWeight < 0f)
		{
			rearWeight = 0f;
		}
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001A5E4 File Offset: 0x000187E4
	public float GetCarPitchAngle(float acceleration)
	{
		float num = 0f;
		float num2 = 0f;
		this.GetPitchWeightRatio(acceleration, ref num, ref num2);
		return -(num2 - this._rearEquilibriumWeightRatio) * Mathf.Clamp(this._maxPitchWeightShiftAngle - this._maxPitchWeightShiftAngleDecrease, 0f, this.MAX_PITCH_WEIGHT_SHIFT_ANGLE) / this._maxPitchWeightShiftRatio;
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0001A638 File Offset: 0x00018838
	public float GetCarPitchAngleFromWeightRatio(float ratio)
	{
		return -(ratio - this._rearEquilibriumWeightRatio) * Mathf.Clamp(this._maxPitchWeightShiftAngle - this._maxPitchWeightShiftAngleDecrease, 0f, this.MAX_PITCH_WEIGHT_SHIFT_ANGLE) / this._maxPitchWeightShiftRatio;
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0001A674 File Offset: 0x00018874
	public void GetPitchWeightRatio(float acceleration, ref float frontWeightRatio, ref float rearWeightRatio)
	{
		this.GetPitchWeightInKg(acceleration, ref frontWeightRatio, ref rearWeightRatio);
		float num = 1f / this.TotalWeightInKg;
		frontWeightRatio *= num;
		rearWeightRatio *= num;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001A6A4 File Offset: 0x000188A4
	public float GetCarRollAngle(float normalizedLateralTorque)
	{
		return Mathf.Lerp(0f, this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease, normalizedLateralTorque);
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001A6C0 File Offset: 0x000188C0
	public float GetCarRollWeightRatioFromAngle(float angle)
	{
		return this._sideEquilibriumWeightRatio + angle * this._maxRollWeightShiftRatio / (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease);
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0001A6E0 File Offset: 0x000188E0
	public float GetCarRollAngleFromWeightRatio(float ratio)
	{
		return (ratio - this._sideEquilibriumWeightRatio) * (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease) / this._maxRollWeightShiftRatio;
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0001A700 File Offset: 0x00018900
	private void VerifyWheelSpecs()
	{
		if (this._wheelBase == 0f)
		{
			global::EB.Debug.LogError("_cgToFrontAxleDistance or _cgToRearAxleDistance isn't set for the wheels", new object[0]);
		}
		if (this._maxPitchWeightShiftRatio == 0f)
		{
			global::EB.Debug.LogError("_maxPitchWeightShiftRatio isn't set for the wheels", new object[0]);
		}
		if (this._maxRollWeightShiftAngle - this._maxRollWeightShiftAngleDecrease == 0f || this._maxRollWeightShiftRatio == 0f)
		{
			global::EB.Debug.LogError("_maxRollWeightShiftAngle or _maxRollWeightShiftRatio isn't set for the wheels", new object[0]);
		}
	}

	// Token: 0x060004B9 RID: 1209 RVA: 0x0001A784 File Offset: 0x00018984
	public void UpgradeWeight(float massDecrease)
	{
		this._massDecrease = massDecrease;
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x0001A790 File Offset: 0x00018990
	public void UpgradeMaxWeightShiftAngle(float maxPitchWeightShiftAngleDecrease, float maxRollWeightShiftAngleDecrease)
	{
		this._maxPitchWeightShiftAngleDecrease = maxPitchWeightShiftAngleDecrease;
		this._maxRollWeightShiftAngleDecrease = maxRollWeightShiftAngleDecrease;
	}

	// Token: 0x0400040F RID: 1039
	public float _mass;

	// Token: 0x04000410 RID: 1040
	public float _cgToFrontAxleDistance;

	// Token: 0x04000411 RID: 1041
	public float _cgToRearAxleDistance;

	// Token: 0x04000412 RID: 1042
	public float _cgHeight;

	// Token: 0x04000413 RID: 1043
	public float _maxPitchWeightShiftAngle;

	// Token: 0x04000414 RID: 1044
	public float _maxRollWeightShiftAngle;

	// Token: 0x04000415 RID: 1045
	private float MAX_PITCH_WEIGHT_SHIFT_ANGLE = 10f;

	// Token: 0x04000416 RID: 1046
	private float _maxPitchWeightShiftRatio = 3.5f;

	// Token: 0x04000417 RID: 1047
	private float _maxRollWeightShiftRatio = 4f;

	// Token: 0x04000418 RID: 1048
	private float _frontEquilibriumWeightRatio = 0.5f;

	// Token: 0x04000419 RID: 1049
	private float _rearEquilibriumWeightRatio = 0.5f;

	// Token: 0x0400041A RID: 1050
	private float _sideEquilibriumWeightRatio = 0.5f;

	// Token: 0x0400041B RID: 1051
	private float _wheelBase;

	// Token: 0x0400041C RID: 1052
	private float _massDecrease;

	// Token: 0x0400041D RID: 1053
	private float _maxPitchWeightShiftAngleDecrease;

	// Token: 0x0400041E RID: 1054
	private float _maxRollWeightShiftAngleDecrease;
}
