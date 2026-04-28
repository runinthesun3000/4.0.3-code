using System;
using UnityEngine;

// Token: 0x020001FE RID: 510
[AddComponentMenu("NGUI/Examples/Window Drag Tilt")]
public class WindowDragTilt : MonoBehaviour
{
	// Token: 0x06000F02 RID: 3842 RVA: 0x0003F648 File Offset: 0x0003D848
	private void Start()
	{
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0003F664 File Offset: 0x0003D864
	private void OnEnable()
	{
		this.mInit = true;
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x0003F670 File Offset: 0x0003D870
	private void CoroutineUpdate(float delta)
	{
		if (this.mInit)
		{
			this.mInit = false;
			this.mTrans = base.transform;
			this.mLastPos = this.mTrans.position;
		}
		Vector3 vector = this.mTrans.position - this.mLastPos;
		this.mLastPos = this.mTrans.position;
		this.mAngle += vector.x * this.degrees;
		this.mAngle = NGUIMath.SpringLerp(this.mAngle, 0f, 20f, delta);
		this.mTrans.localRotation = Quaternion.Euler(0f, 0f, -this.mAngle);
	}

	// Token: 0x0400088A RID: 2186
	public int updateOrder;

	// Token: 0x0400088B RID: 2187
	public float degrees = 30f;

	// Token: 0x0400088C RID: 2188
	private Vector3 mLastPos;

	// Token: 0x0400088D RID: 2189
	private Transform mTrans;

	// Token: 0x0400088E RID: 2190
	private float mAngle;

	// Token: 0x0400088F RID: 2191
	private bool mInit = true;
}
