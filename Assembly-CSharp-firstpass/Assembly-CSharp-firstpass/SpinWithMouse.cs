using System;
using UnityEngine;

// Token: 0x020001FB RID: 507
[AddComponentMenu("NGUI/Examples/Spin With Mouse")]
public class SpinWithMouse : MonoBehaviour
{
	// Token: 0x06000EF8 RID: 3832 RVA: 0x0003F0F4 File Offset: 0x0003D2F4
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x0003F104 File Offset: 0x0003D304
	private void OnDrag(Vector2 delta)
	{
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		if (this.target != null)
		{
			this.target.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.target.localRotation;
		}
		else
		{
			this.mTrans.localRotation = Quaternion.Euler(0f, -0.5f * delta.x * this.speed, 0f) * this.mTrans.localRotation;
		}
	}

	// Token: 0x0400087C RID: 2172
	public Transform target;

	// Token: 0x0400087D RID: 2173
	public float speed = 1f;

	// Token: 0x0400087E RID: 2174
	private Transform mTrans;
}
