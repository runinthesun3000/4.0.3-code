using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000093 RID: 147
public class CarTorque : MonoBehaviour
{
	// Token: 0x06000487 RID: 1159 RVA: 0x00019E38 File Offset: 0x00018038
	private void Awake()
	{
		this.Initialize();
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00019E40 File Offset: 0x00018040
	public void Initialize()
	{
		int length = Enum.GetValues(typeof(CarTorque.TORQUE_UPGRADE_TYPE)).Length;
		for (int i = 0; i < length; i++)
		{
			float num = 0f;
			if (this._torqueUpgradeIncreaseList.TryGetValue((CarTorque.TORQUE_UPGRADE_TYPE)i, out num))
			{
				this._torqueUpgradeIncreaseList[(CarTorque.TORQUE_UPGRADE_TYPE)i] = 0f;
			}
			else
			{
				this._torqueUpgradeIncreaseList.Add((CarTorque.TORQUE_UPGRADE_TYPE)i, 0f);
			}
		}
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00019EB4 File Offset: 0x000180B4
	public void CopyFrom(CarTorque fromData)
	{
		this._torqueCurve = fromData._torqueCurve;
		this._engineBrakingCurve = fromData._engineBrakingCurve;
		this._minRPM = fromData._minRPM;
		this._redZone = fromData._redZone;
		this._maxRPM = fromData._maxRPM;
		this._maxDisplayedRPM = fromData._maxDisplayedRPM;
		this._minRevRPM = fromData._minRevRPM;
		this._maxRevRPM = fromData._maxRevRPM;
		this._revRPMIncAmount = fromData._revRPMIncAmount;
		this._perfectShiftRPM = fromData._perfectShiftRPM;
		this._aspirationType = fromData._aspirationType;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00019F48 File Offset: 0x00018148
	public float GetTorqueInNm(float rpm)
	{
		return (this._torqueUpgradeIncrease + this._torqueCurve.Evaluate(rpm)) * 1.356f;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00019F64 File Offset: 0x00018164
	public float GetTorqueInLbFt(float rpm)
	{
		return this._torqueUpgradeIncrease + this._torqueCurve.Evaluate(rpm);
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x00019F7C File Offset: 0x0001817C
	public float GetStockTorqueInLbFt(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm);
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x00019F8C File Offset: 0x0001818C
	public float GetTorqueUpgradeIncrease()
	{
		return this._torqueUpgradeIncrease;
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00019F94 File Offset: 0x00018194
	public float GetHP(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm) * rpm / 5252f;
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00019FAC File Offset: 0x000181AC
	public float GetHPInKw(float rpm)
	{
		return this._torqueCurve.Evaluate(rpm) * rpm / 5252f * 0.735f;
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x00019FC8 File Offset: 0x000181C8
	public float GetHPForTorque(float rpm, float torque)
	{
		return torque * rpm / 5252f;
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x00019FD4 File Offset: 0x000181D4
	public float GetHPForTorqueInKw(float rpm, float torque)
	{
		return torque * rpm / 5252f * 0.735f;
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x00019FE8 File Offset: 0x000181E8
	public float GetEngineBrakingForceInLbFt(float rpm)
	{
		return (!this._engineBrakingForceOn) ? 0f : this._engineBrakingCurve.Evaluate(rpm);
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x0001A00C File Offset: 0x0001820C
	public float GetEngineBrakingInNm(float rpm)
	{
		return (!this._engineBrakingForceOn) ? 0f : (this._engineBrakingCurve.Evaluate(rpm) * 1.356f);
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000494 RID: 1172 RVA: 0x0001A038 File Offset: 0x00018238
	public float MinRevRPM
	{
		get
		{
			return this._minRevRPM;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001A040 File Offset: 0x00018240
	public float MaxRevRPM
	{
		get
		{
			return this._maxRevRPM;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001A048 File Offset: 0x00018248
	public float RevRPMIncAmount
	{
		get
		{
			return this._revRPMIncAmount;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001A050 File Offset: 0x00018250
	public float MinRPM
	{
		get
		{
			return this._minRPM;
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001A058 File Offset: 0x00018258
	public float MaxRPM
	{
		get
		{
			return this._maxRPM;
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001A060 File Offset: 0x00018260
	public float MaxDisplayedRPM
	{
		get
		{
			return this._maxDisplayedRPM;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001A068 File Offset: 0x00018268
	public float RedZone
	{
		get
		{
			return this._redZone + this._redZoneIncrease;
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x0600049B RID: 1179 RVA: 0x0001A078 File Offset: 0x00018278
	public float ShiftWindowPercentage
	{
		get
		{
			return this._shiftWindowPercentage + this._shiftWindowPercentageIncrease;
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x0600049C RID: 1180 RVA: 0x0001A088 File Offset: 0x00018288
	public float StartShiftWindowPercentage
	{
		get
		{
			return this._startShiftWindowPercentage + this._startShiftWindowPercentageIncrease;
		}
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0001A098 File Offset: 0x00018298
	public void ToggleEngineBrakingForce(bool engineBrakingForceOn)
	{
		this._engineBrakingForceOn = engineBrakingForceOn;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x0001A0A4 File Offset: 0x000182A4
	public bool IsPerfectShift(float rpm, int gear)
	{
		if (gear >= this._perfectShiftRPM.Length)
		{
			global::EB.Debug.LogError(string.Concat(new object[]
			{
				"Gear = ",
				gear,
				", only have ",
				this._perfectShiftRPM.Length,
				" entries in perfectShiftRPM table"
			}), new object[0]);
			return false;
		}
		if (gear == 0)
		{
			return rpm > this._perfectShiftRPM[gear] - this.StartShiftWindowPercentage * this._perfectShiftRPM[gear] && rpm < this._perfectShiftRPM[gear] + this.StartShiftWindowPercentage * this._perfectShiftRPM[gear];
		}
		return rpm > this._perfectShiftRPM[gear] - this.ShiftWindowPercentage * this._perfectShiftRPM[gear] && rpm < this._perfectShiftRPM[gear] + this.ShiftWindowPercentage * this._perfectShiftRPM[gear];
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x0001A190 File Offset: 0x00018390
	public float GetQuarterMile(float carWeight)
	{
		float num = 0f;
		for (int i = 0; i < this._perfectShiftRPM.Length; i++)
		{
			num += this._perfectShiftRPM[i];
		}
		float num2 = num / (float)this._perfectShiftRPM.Length;
		return Mathf.Pow(carWeight / this.GetHP(num2), 0.333333343f) * 6.269f;
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0001A1EC File Offset: 0x000183EC
	public float PerfectShiftRPM(int gear)
	{
		if (gear < this._perfectShiftRPM.Length)
		{
			return this._perfectShiftRPM[gear];
		}
		global::EB.Debug.LogError("Perfect shift rpm is not initialized", new object[0]);
		return 0f;
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x0001A228 File Offset: 0x00018428
	public void CalculatePerfectShiftRPM(CarGear carGear, float rpmIncrement, float gearTimesTorqueDiffIncrement, float gearTimesTorqueMaxDifference)
	{
		this._perfectShiftRPM = new float[carGear.GetTotalGears() + 1];
		this._perfectShiftRPM[0] = this.RedZone / 2f;
		this._perfectShiftRPM[carGear.GetTotalGears()] = this._maxRPM;
		for (int i = 1; i < carGear.GetTotalGears(); i++)
		{
			bool flag = false;
			for (float num = 1f; num < gearTimesTorqueMaxDifference; num += gearTimesTorqueDiffIncrement)
			{
				float gearRatio = carGear.GetGearRatio(i);
				float gearRatio2 = carGear.GetGearRatio(i + 1);
				for (float num2 = 3500f; num2 < this._maxRPM; num2 += rpmIncrement)
				{
					float torqueInLbFt = this.GetTorqueInLbFt(num2);
					for (float num3 = 3500f; num3 < this._maxRPM; num3 += rpmIncrement)
					{
						float torqueInLbFt2 = this.GetTorqueInLbFt(num3);
						if (Mathf.Abs(torqueInLbFt * gearRatio - torqueInLbFt2 * gearRatio2) < num)
						{
							this._perfectShiftRPM[i] = num2;
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (!flag)
			{
				global::EB.Debug.LogWarning("Perfect shift RPM cannot be calculated for Gear " + i, new object[0]);
			}
		}
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0001A364 File Offset: 0x00018564
	public void UpgradeRedZone(float redZoneIncrease)
	{
		this._redZoneIncrease = redZoneIncrease;
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0001A370 File Offset: 0x00018570
	public void UpgradeTorque(CarTorque.TORQUE_UPGRADE_TYPE torqueUpgradeType, float torque)
	{
		this._torqueUpgradeIncreaseList[torqueUpgradeType] = torque;
		int length = Enum.GetValues(typeof(CarTorque.TORQUE_UPGRADE_TYPE)).Length;
		this._torqueUpgradeIncrease = 0f;
		for (int i = 0; i < length; i++)
		{
			this._torqueUpgradeIncrease += this._torqueUpgradeIncreaseList[(CarTorque.TORQUE_UPGRADE_TYPE)i];
		}
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001A3D8 File Offset: 0x000185D8
	public void UpgradeShiftWindow(float shiftWindowPercentageIncrease, float startShiftWindowPercentageIncrease)
	{
		this._shiftWindowPercentageIncrease = shiftWindowPercentageIncrease;
		this._startShiftWindowPercentageIncrease = startShiftWindowPercentageIncrease;
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001A3E8 File Offset: 0x000185E8
	public CarTorque.ASPIRATION_TYPE Aspiration
	{
		get
		{
			return this._aspirationType;
		}
	}

	// Token: 0x040003F2 RID: 1010
	public AnimationCurve _torqueCurve;

	// Token: 0x040003F3 RID: 1011
	public AnimationCurve _engineBrakingCurve;

	// Token: 0x040003F4 RID: 1012
	public float _minRPM;

	// Token: 0x040003F5 RID: 1013
	public float _redZone;

	// Token: 0x040003F6 RID: 1014
	public float _maxRPM;

	// Token: 0x040003F7 RID: 1015
	public float _maxDisplayedRPM;

	// Token: 0x040003F8 RID: 1016
	public float _minRevRPM;

	// Token: 0x040003F9 RID: 1017
	public float _maxRevRPM;

	// Token: 0x040003FA RID: 1018
	public float _revRPMIncAmount;

	// Token: 0x040003FB RID: 1019
	public float[] _perfectShiftRPM;

	// Token: 0x040003FC RID: 1020
	public CarTorque.ASPIRATION_TYPE _aspirationType;

	// Token: 0x040003FD RID: 1021
	private float _torqueUpgradeIncrease;

	// Token: 0x040003FE RID: 1022
	private float _redZoneIncrease;

	// Token: 0x040003FF RID: 1023
	private float _shiftWindowPercentage = 0.05f;

	// Token: 0x04000400 RID: 1024
	private float _startShiftWindowPercentage = 0.05f;

	// Token: 0x04000401 RID: 1025
	private float _shiftWindowPercentageIncrease;

	// Token: 0x04000402 RID: 1026
	private float _startShiftWindowPercentageIncrease;

	// Token: 0x04000403 RID: 1027
	private bool _engineBrakingForceOn = true;

	// Token: 0x04000404 RID: 1028
	private Dictionary<CarTorque.TORQUE_UPGRADE_TYPE, float> _torqueUpgradeIncreaseList = new Dictionary<CarTorque.TORQUE_UPGRADE_TYPE, float>();

	// Token: 0x02000094 RID: 148
	public enum TORQUE_UPGRADE_TYPE
	{
		// Token: 0x04000406 RID: 1030
		ENGINE,
		// Token: 0x04000407 RID: 1031
		INTAKE,
		// Token: 0x04000408 RID: 1032
		EXHAUST,
		// Token: 0x04000409 RID: 1033
		NOS,
		// Token: 0x0400040A RID: 1034
		BOOST
	}

	// Token: 0x02000095 RID: 149
	public enum ASPIRATION_TYPE
	{
		// Token: 0x0400040C RID: 1036
		NORMAL,
		// Token: 0x0400040D RID: 1037
		TURBO_CHARGED,
		// Token: 0x0400040E RID: 1038
		SUPER_CHARGED
	}
}
