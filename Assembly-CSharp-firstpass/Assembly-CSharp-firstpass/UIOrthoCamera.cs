using System;
using UnityEngine;

// Token: 0x0200026A RID: 618
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/UI/Orthographic Camera")]
public class UIOrthoCamera : MonoBehaviour
{
	// Token: 0x0600120D RID: 4621 RVA: 0x00054C60 File Offset: 0x00052E60
	private void Start()
	{
		this.mCam = base.camera;
		this.mTrans = base.transform;
		this.mCam.orthographic = true;
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x00054C94 File Offset: 0x00052E94
	private void Update()
	{
		float num = this.mCam.rect.yMin * (float)Screen.height;
		float num2 = this.mCam.rect.yMax * (float)Screen.height;
		float num3 = (num2 - num) * 0.5f * this.mTrans.lossyScale.y;
		if (!Mathf.Approximately(this.mCam.orthographicSize, num3))
		{
			this.mCam.orthographicSize = num3;
		}
	}

	// Token: 0x04000B8B RID: 2955
	private Camera mCam;

	// Token: 0x04000B8C RID: 2956
	private Transform mTrans;
}
