using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class CarCameraController : MonoBehaviour
{
	// Token: 0x06000274 RID: 628 RVA: 0x0000EC2C File Offset: 0x0000CE2C
	private void Start()
	{
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000EC30 File Offset: 0x0000CE30
	private void Update()
	{
		if (this._locator_camera_drift_left == null)
		{
			return;
		}
		base.transform.position = this._locator_camera_drift_left.transform.position;
		base.transform.rotation = this._locator_camera_drift_left.transform.rotation;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000EC88 File Offset: 0x0000CE88
	private void OnPlayerReady(GameObject player)
	{
		this._locator_camera_drift_left = player;
	}

	// Token: 0x040001DC RID: 476
	public GameObject _locator_camera_drift_left;
}
