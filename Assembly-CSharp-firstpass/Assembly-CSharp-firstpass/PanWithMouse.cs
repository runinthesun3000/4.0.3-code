using System;
using UnityEngine;

// Token: 0x020001F6 RID: 502
[AddComponentMenu("NGUI/Examples/Pan With Mouse")]
public class PanWithMouse : IgnoreTimeScale
{
	// Token: 0x06000EE9 RID: 3817 RVA: 0x0003EAA8 File Offset: 0x0003CCA8
	private void Start()
	{
		this.mTrans = base.transform;
		this.mStart = this.mTrans.localRotation;
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0003EAC8 File Offset: 0x0003CCC8
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		Vector3 mousePosition = Input.mousePosition;
		float num2 = (float)Screen.width * 0.5f;
		float num3 = (float)Screen.height * 0.5f;
		if (this.range < 0.1f)
		{
			this.range = 0.1f;
		}
		float num4 = Mathf.Clamp((mousePosition.x - num2) / num2 / this.range, -1f, 1f);
		float num5 = Mathf.Clamp((mousePosition.y - num3) / num3 / this.range, -1f, 1f);
		this.mRot = Vector2.Lerp(this.mRot, new Vector2(num4, num5), num * 5f);
		this.mTrans.localRotation = this.mStart * Quaternion.Euler(-this.mRot.y * this.degrees.y, this.mRot.x * this.degrees.x, 0f);
	}

	// Token: 0x0400086C RID: 2156
	public Vector2 degrees = new Vector2(5f, 3f);

	// Token: 0x0400086D RID: 2157
	public float range = 1f;

	// Token: 0x0400086E RID: 2158
	private Transform mTrans;

	// Token: 0x0400086F RID: 2159
	private Quaternion mStart;

	// Token: 0x04000870 RID: 2160
	private Vector2 mRot = Vector2.zero;
}
