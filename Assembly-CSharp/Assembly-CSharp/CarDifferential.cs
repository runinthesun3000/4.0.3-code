using System;
using UnityEngine;

// Token: 0x02000087 RID: 135
public class CarDifferential : MonoBehaviour
{
	// Token: 0x060003CA RID: 970 RVA: 0x000160FC File Offset: 0x000142FC
	public void CopyFrom(CarDifferential fromData)
	{
		this._differentialRatio = fromData._differentialRatio;
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x060003CB RID: 971 RVA: 0x0001610C File Offset: 0x0001430C
	public float DifferentialRatio
	{
		get
		{
			return this._differentialRatio + this._differentialRatioIncrease;
		}
	}

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060003CC RID: 972 RVA: 0x0001611C File Offset: 0x0001431C
	public float DifferentialRatioStock
	{
		get
		{
			return this._differentialRatio;
		}
	}

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060003CD RID: 973 RVA: 0x00016124 File Offset: 0x00014324
	public float DifferentialRatioIncrease
	{
		get
		{
			return this._differentialRatioIncrease;
		}
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0001612C File Offset: 0x0001432C
	public void UpgradeDifferentialRatio(float differentialRatioIncrease)
	{
		if (this._differentialRatio + differentialRatioIncrease <= 0f)
		{
			return;
		}
		this._differentialRatioIncrease = differentialRatioIncrease;
	}

	// Token: 0x04000346 RID: 838
	public float _differentialRatio;

	// Token: 0x04000347 RID: 839
	private float _differentialRatioIncrease;
}
