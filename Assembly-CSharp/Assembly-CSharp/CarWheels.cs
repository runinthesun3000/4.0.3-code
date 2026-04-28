using System;
using UnityEngine;

// Token: 0x02000097 RID: 151
public class CarWheels : MonoBehaviour
{
	// Token: 0x060004BC RID: 1212 RVA: 0x0001A7B0 File Offset: 0x000189B0
	private void Start()
	{
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0001A7B4 File Offset: 0x000189B4
	private void Update()
	{
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0001A7B8 File Offset: 0x000189B8
	public void CopyFrom(CarWheels fromData)
	{
		this._WheelSlipRatioCurve = fromData._WheelSlipRatioCurve;
		this._frontWheelRadius = fromData._frontWheelRadius;
		this._backWheelRadius = fromData._backWheelRadius;
		this._frictionCoefficient = fromData._frictionCoefficient;
		this._wheelMass = fromData._wheelMass;
		this._carDifferential = fromData._carDifferential;
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x060004BF RID: 1215 RVA: 0x0001A810 File Offset: 0x00018A10
	public float FrontWheelRadius
	{
		get
		{
			return this._frontWheelRadius;
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001A818 File Offset: 0x00018A18
	public float BackWheelRadius
	{
		get
		{
			return this._backWheelRadius;
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0001A820 File Offset: 0x00018A20
	public float FrictionCoefficient
	{
		get
		{
			return this._frictionCoefficient + this._frictionCoefficientIncrease;
		}
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001A830 File Offset: 0x00018A30
	public float GetSlipRatio(float longtitudinalForce)
	{
		return this._WheelSlipRatioCurve.Evaluate(longtitudinalForce);
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060004C3 RID: 1219 RVA: 0x0001A840 File Offset: 0x00018A40
	public CarWheels.CAR_DIFFERENTIAL Differential
	{
		get
		{
			return this._carDifferential;
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0001A848 File Offset: 0x00018A48
	public float FrontWheelInertia
	{
		get
		{
			return this._frontWheelRadius * this._frontWheelRadius * this._wheelMass;
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0001A860 File Offset: 0x00018A60
	public float BackWheelInertia
	{
		get
		{
			return this._backWheelRadius * this._backWheelRadius * this._wheelMass;
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001A878 File Offset: 0x00018A78
	public float DifferentialWheelInertia
	{
		get
		{
			return (this._carDifferential != CarWheels.CAR_DIFFERENTIAL.BWD) ? this.FrontWheelInertia : this.BackWheelInertia;
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001A898 File Offset: 0x00018A98
	public float DifferentialWheelRadius
	{
		get
		{
			return (this._carDifferential != CarWheels.CAR_DIFFERENTIAL.BWD) ? this._frontWheelRadius : this._backWheelRadius;
		}
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0001A8B8 File Offset: 0x00018AB8
	public void UpgradeFrictionCoefficient(float frictionCoefficientIncrease)
	{
		if (this._frictionCoefficient + this._frictionCoefficientIncrease <= 0f)
		{
			return;
		}
		this._frictionCoefficientIncrease = frictionCoefficientIncrease;
	}

	// Token: 0x0400041F RID: 1055
	public AnimationCurve _WheelSlipRatioCurve;

	// Token: 0x04000420 RID: 1056
	public float _frontWheelRadius;

	// Token: 0x04000421 RID: 1057
	public float _backWheelRadius;

	// Token: 0x04000422 RID: 1058
	public float _frictionCoefficient;

	// Token: 0x04000423 RID: 1059
	public float _wheelMass;

	// Token: 0x04000424 RID: 1060
	public CarWheels.CAR_DIFFERENTIAL _carDifferential = CarWheels.CAR_DIFFERENTIAL.BWD;

	// Token: 0x04000425 RID: 1061
	private float _frictionCoefficientIncrease;

	// Token: 0x02000098 RID: 152
	public enum WHEELS
	{
		// Token: 0x04000427 RID: 1063
		FL,
		// Token: 0x04000428 RID: 1064
		FR,
		// Token: 0x04000429 RID: 1065
		RL,
		// Token: 0x0400042A RID: 1066
		RR,
		// Token: 0x0400042B RID: 1067
		COUNT
	}

	// Token: 0x02000099 RID: 153
	public enum CAR_DIFFERENTIAL
	{
		// Token: 0x0400042D RID: 1069
		FWD,
		// Token: 0x0400042E RID: 1070
		BWD,
		// Token: 0x0400042F RID: 1071
		AWD,
		// Token: 0x04000430 RID: 1072
		COUNT
	}
}
