using System;
using UnityEngine;

// Token: 0x020001FD RID: 509
[AddComponentMenu("NGUI/Examples/Window Auto-Yaw")]
public class WindowAutoYaw : MonoBehaviour
{
	// Token: 0x06000EFE RID: 3838 RVA: 0x0003F554 File Offset: 0x0003D754
	private void OnDisable()
	{
		this.mTrans.localRotation = Quaternion.identity;
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x0003F568 File Offset: 0x0003D768
	private void Start()
	{
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.mTrans = base.transform;
		UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x0003F5C0 File Offset: 0x0003D7C0
	private void CoroutineUpdate(float delta)
	{
		if (this.uiCamera != null)
		{
			Vector3 vector = this.uiCamera.WorldToViewportPoint(this.mTrans.position);
			this.mTrans.localRotation = Quaternion.Euler(0f, (vector.x * 2f - 1f) * this.yawAmount, 0f);
		}
	}

	// Token: 0x04000886 RID: 2182
	public int updateOrder;

	// Token: 0x04000887 RID: 2183
	public Camera uiCamera;

	// Token: 0x04000888 RID: 2184
	public float yawAmount = 20f;

	// Token: 0x04000889 RID: 2185
	private Transform mTrans;
}
