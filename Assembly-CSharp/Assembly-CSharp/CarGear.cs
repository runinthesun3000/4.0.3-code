using System;
using EB;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class CarGear : MonoBehaviour
{
	// Token: 0x06000450 RID: 1104 RVA: 0x00019044 File Offset: 0x00017244
	public void CopyFrom(CarGear fromData)
	{
		this._transmissionEfficiency = fromData._transmissionEfficiency;
		this._flywheelShiftDelay = fromData._flywheelShiftDelay;
		this._gearRatio = fromData._gearRatio;
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x06000451 RID: 1105 RVA: 0x00019078 File Offset: 0x00017278
	public int Gear
	{
		get
		{
			return this._gear;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x06000452 RID: 1106 RVA: 0x00019080 File Offset: 0x00017280
	public float TransmissionEfficiency
	{
		get
		{
			return this._transmissionEfficiency;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06000453 RID: 1107 RVA: 0x00019088 File Offset: 0x00017288
	public float FlywheelShiftDelay
	{
		get
		{
			return this._flywheelShiftDelay - this._flywheelShiftDelayDecrease;
		}
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00019098 File Offset: 0x00017298
	public int GetTotalGears()
	{
		return this._gearRatio.Length - 1;
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x000190A4 File Offset: 0x000172A4
	public void UpdateGearAutoShift(float rpm, float perfectShiftRPM, float acceleration, bool eBraking)
	{
		if (acceleration <= 0f && eBraking)
		{
			if (rpm < perfectShiftRPM - 100f)
			{
				this.ShiftDown(2);
			}
		}
		else if (rpm >= perfectShiftRPM)
		{
			this.ShiftUp();
		}
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x000190EC File Offset: 0x000172EC
	public void UpgradeTransmissionEfficiency(float efficiencyMultiplier)
	{
		if (!this._transmissionUpgradeApplied)
		{
			this._transmissionUpgradeApplied = true;
			efficiencyMultiplier = Mathf.Max(1f, efficiencyMultiplier);
			this._transmissionEfficiency *= efficiencyMultiplier;
		}
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x0001911C File Offset: 0x0001731C
	public int ShiftUp()
	{
		this._gear = Mathf.Clamp(this._gear + 1, 0, this.GetTotalGears());
		return this._gear;
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0001914C File Offset: 0x0001734C
	public int ShiftDown(int minShift = 1)
	{
		this._gear = Mathf.Clamp(this._gear - 1, minShift, this.GetTotalGears());
		return this._gear;
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x0001917C File Offset: 0x0001737C
	public void PutInNeutral()
	{
		this._gear = 0;
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x00019188 File Offset: 0x00017388
	public float GetGearRatio(int gear)
	{
		if (gear < 0 || gear >= this._gearRatio.Length)
		{
			global::EB.Debug.LogError("The vehicle does not have gear " + gear, new object[0]);
		}
		return this._gearRatio[gear];
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x000191D0 File Offset: 0x000173D0
	public float GetGearRatio()
	{
		if (this._gear < 0 || this._gear >= this._gearRatio.Length)
		{
			global::EB.Debug.LogError("The vehicle does not have gear " + this._gear, new object[0]);
		}
		return this._gearRatio[this._gear];
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x0001922C File Offset: 0x0001742C
	public void UpgradeFlywheelShiftDelay(float flywheelShiftDelayDecrease)
	{
		this._flywheelShiftDelayDecrease = flywheelShiftDelayDecrease;
	}

	// Token: 0x040003C1 RID: 961
	public float _transmissionEfficiency = 0.7f;

	// Token: 0x040003C2 RID: 962
	public float _flywheelShiftDelay = 0.5f;

	// Token: 0x040003C3 RID: 963
	public float[] _gearRatio = new float[7];

	// Token: 0x040003C4 RID: 964
	private int _gear;

	// Token: 0x040003C5 RID: 965
	private float _flywheelShiftDelayDecrease;

	// Token: 0x040003C6 RID: 966
	private bool _transmissionUpgradeApplied;
}
