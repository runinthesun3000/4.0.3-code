using System;
using UnityEngine;

// Token: 0x020001FA RID: 506
[AddComponentMenu("NGUI/Examples/Spin")]
public class Spin : MonoBehaviour
{
	// Token: 0x06000EF3 RID: 3827 RVA: 0x0003F00C File Offset: 0x0003D20C
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRb = base.rigidbody;
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0003F028 File Offset: 0x0003D228
	private void Update()
	{
		if (this.mRb == null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x0003F048 File Offset: 0x0003D248
	private void FixedUpdate()
	{
		if (this.mRb != null)
		{
			this.ApplyDelta(Time.deltaTime);
		}
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0003F068 File Offset: 0x0003D268
	public void ApplyDelta(float delta)
	{
		delta *= 360f;
		Quaternion quaternion = Quaternion.Euler(this.rotationsPerSecond * delta);
		if (this.mRb == null)
		{
			this.mTrans.rotation = this.mTrans.rotation * quaternion;
		}
		else
		{
			this.mRb.MoveRotation(this.mRb.rotation * quaternion);
		}
	}

	// Token: 0x04000879 RID: 2169
	public Vector3 rotationsPerSecond = new Vector3(0f, 0.1f, 0f);

	// Token: 0x0400087A RID: 2170
	private Rigidbody mRb;

	// Token: 0x0400087B RID: 2171
	private Transform mTrans;
}
