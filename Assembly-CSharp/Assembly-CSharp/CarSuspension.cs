using System;
using UnityEngine;

// Token: 0x0200008F RID: 143
public class CarSuspension : MonoBehaviour
{
	// Token: 0x06000478 RID: 1144 RVA: 0x00019AF8 File Offset: 0x00017CF8
	public void CopyFrom(CarSuspension fromData)
	{
		this._springEquilibriumValue = fromData._springEquilibriumValue;
		this._stiffness = fromData._stiffness;
		this._dampingFactor = fromData._dampingFactor;
		this._frequency = fromData._frequency;
		this._mass = fromData._mass;
		this._animationWeight = fromData._animationWeight;
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x0600047A RID: 1146 RVA: 0x00019B5C File Offset: 0x00017D5C
	// (set) Token: 0x06000479 RID: 1145 RVA: 0x00019B50 File Offset: 0x00017D50
	public float SpringEquilibriumValue
	{
		get
		{
			return this._springEquilibriumValue;
		}
		set
		{
			this._springEquilibriumValue = value;
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x0600047C RID: 1148 RVA: 0x00019B70 File Offset: 0x00017D70
	// (set) Token: 0x0600047B RID: 1147 RVA: 0x00019B64 File Offset: 0x00017D64
	public float SpringStiffness
	{
		get
		{
			return this._stiffness;
		}
		set
		{
			this._stiffness = value;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x0600047E RID: 1150 RVA: 0x00019B84 File Offset: 0x00017D84
	// (set) Token: 0x0600047D RID: 1149 RVA: 0x00019B78 File Offset: 0x00017D78
	public float SpringDampingFactor
	{
		get
		{
			return this._dampingFactor;
		}
		set
		{
			this._dampingFactor = value;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000480 RID: 1152 RVA: 0x00019B98 File Offset: 0x00017D98
	// (set) Token: 0x0600047F RID: 1151 RVA: 0x00019B8C File Offset: 0x00017D8C
	public float Mass
	{
		get
		{
			return this._mass;
		}
		set
		{
			this._mass = value;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000481 RID: 1153 RVA: 0x00019BA0 File Offset: 0x00017DA0
	public float CurrentPitchValue
	{
		get
		{
			return this._blocks[0].curLocation;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000482 RID: 1154 RVA: 0x00019BB4 File Offset: 0x00017DB4
	public float CurrentRollValue
	{
		get
		{
			return this._blocks[1].curLocation;
		}
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x00019BC8 File Offset: 0x00017DC8
	public void Initialize()
	{
		for (int i = 0; i < 2; i++)
		{
			this._grounds[i].curLocation = 0f;
			this._grounds[i].prevLocation = 0f;
			this._grounds[i].initialLocation = 0f;
			this._blocks[i].curLocation = this._grounds[i].curLocation + this._springEquilibriumValue;
		}
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x00019C54 File Offset: 0x00017E54
	public void ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE forceType, float force)
	{
		this._blocks[(int)forceType].curLocation = force;
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x00019C68 File Offset: 0x00017E68
	public void UpdateSuspension()
	{
		this._curTime += Time.deltaTime;
		if (Time.deltaTime > 0f)
		{
			for (int i = 0; i < 2; i++)
			{
				this._grounds[i].prevLocation = this._grounds[i].curLocation;
				this._grounds[i].curLocation = this._grounds[i].initialLocation + 70f * Mathf.Sin(6.28318548f * this._frequency * this._curTime);
				this._grounds[i].velocity = (this._grounds[i].curLocation - this._grounds[i].prevLocation) / Time.deltaTime;
				float num = this._stiffness * (this._blocks[i].curLocation - this._grounds[i].curLocation - this._springEquilibriumValue);
				float num2 = this._dampingFactor * (this._blocks[i].velocity - this._grounds[i].velocity);
				float num3 = (num + num2) / this._mass;
				CarSuspension.BouncingBlock[] blocks = this._blocks;
				int num4 = i;
				blocks[num4].velocity = blocks[num4].velocity + num3 * Time.deltaTime;
				CarSuspension.BouncingBlock[] blocks2 = this._blocks;
				int num5 = i;
				blocks2[num5].curLocation = blocks2[num5].curLocation + this._blocks[i].velocity * Time.deltaTime;
			}
		}
	}

	// Token: 0x040003DF RID: 991
	public float _springEquilibriumValue = 0.5f;

	// Token: 0x040003E0 RID: 992
	public float _stiffness = -43f;

	// Token: 0x040003E1 RID: 993
	public float _dampingFactor = -10f;

	// Token: 0x040003E2 RID: 994
	public float _frequency;

	// Token: 0x040003E3 RID: 995
	public float _mass = 3.5f;

	// Token: 0x040003E4 RID: 996
	public float _animationWeight = 1f;

	// Token: 0x040003E5 RID: 997
	private CarSuspension.BouncingBlock[] _blocks = new CarSuspension.BouncingBlock[2];

	// Token: 0x040003E6 RID: 998
	private CarSuspension.Ground[] _grounds = new CarSuspension.Ground[2];

	// Token: 0x040003E7 RID: 999
	private float _curTime;

	// Token: 0x02000090 RID: 144
	public struct Ground
	{
		// Token: 0x040003E8 RID: 1000
		public float initialLocation;

		// Token: 0x040003E9 RID: 1001
		public float curLocation;

		// Token: 0x040003EA RID: 1002
		public float prevLocation;

		// Token: 0x040003EB RID: 1003
		public float velocity;
	}

	// Token: 0x02000091 RID: 145
	public struct BouncingBlock
	{
		// Token: 0x040003EC RID: 1004
		public float curLocation;

		// Token: 0x040003ED RID: 1005
		public float velocity;
	}

	// Token: 0x02000092 RID: 146
	public enum FLIGHT_DYNAMIC_FORCE
	{
		// Token: 0x040003EF RID: 1007
		PITCH,
		// Token: 0x040003F0 RID: 1008
		ROLL,
		// Token: 0x040003F1 RID: 1009
		COUNT
	}
}
