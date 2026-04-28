using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class AudioLerper
{
	// Token: 0x060001E2 RID: 482 RVA: 0x0000B250 File Offset: 0x00009450
	public void Lerp(float TargetValue, float Duration)
	{
		if (!this.GetIsLerping() && Utilities.AreFloatsEqual(this.m_Value, TargetValue))
		{
			return;
		}
		Duration = Mathf.Max(Duration, 0f);
		this.m_TargetValue = TargetValue;
		if (Utilities.AreFloatsEqual(0f, Duration))
		{
			this.m_Value = TargetValue;
		}
		else
		{
			this.m_Slope = (TargetValue - this.m_Value) / Duration;
		}
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000B2BC File Offset: 0x000094BC
	public void Update(float TimeDelta)
	{
		if (this.GetIsLerping())
		{
			this.m_Value += this.m_Slope * TimeDelta;
			if (this.m_Slope > 0f)
			{
				this.m_Value = Mathf.Min(this.m_Value, this.m_TargetValue);
			}
			else
			{
				this.m_Value = Mathf.Max(this.m_Value, this.m_TargetValue);
			}
		}
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000B32C File Offset: 0x0000952C
	public bool GetIsLerping()
	{
		return !Utilities.AreFloatsEqual(this.m_Value, this.m_TargetValue);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000B348 File Offset: 0x00009548
	public float GetValue()
	{
		return this.m_Value;
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000B350 File Offset: 0x00009550
	public float GetTargetValue()
	{
		return this.m_TargetValue;
	}

	// Token: 0x0400016D RID: 365
	private float m_Value;

	// Token: 0x0400016E RID: 366
	private float m_TargetValue;

	// Token: 0x0400016F RID: 367
	private float m_Slope;
}
