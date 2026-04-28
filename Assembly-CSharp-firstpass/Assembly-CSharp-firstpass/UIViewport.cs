using System;
using UnityEngine;

// Token: 0x0200027A RID: 634
[AddComponentMenu("NGUI/UI/Viewport Camera")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UIViewport : MonoBehaviour
{
	// Token: 0x06001298 RID: 4760 RVA: 0x0005976C File Offset: 0x0005796C
	private void Start()
	{
		this.mCam = base.camera;
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x000597A4 File Offset: 0x000579A4
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
			Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = this.fullSize * rect.height;
			if (rect != this.mCam.rect)
			{
				this.mCam.rect = rect;
			}
			if (this.mCam.orthographicSize != num)
			{
				this.mCam.orthographicSize = num;
			}
		}
	}

	// Token: 0x04000C02 RID: 3074
	public Camera sourceCamera;

	// Token: 0x04000C03 RID: 3075
	public Transform topLeft;

	// Token: 0x04000C04 RID: 3076
	public Transform bottomRight;

	// Token: 0x04000C05 RID: 3077
	public float fullSize = 1f;

	// Token: 0x04000C06 RID: 3078
	private Camera mCam;
}
