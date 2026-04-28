using System;
using UnityEngine;

// Token: 0x02000059 RID: 89
public class RaceTransitionSnapRotation : MonoBehaviour
{
	// Token: 0x06000293 RID: 659 RVA: 0x0000F4A4 File Offset: 0x0000D6A4
	private void Start()
	{
		this._cameraToLookAt = GameObject.Find("Main Camera").GetComponentInChildren<Camera>();
		base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, this._cameraToLookAt.transform.eulerAngles.y + 180f, base.transform.eulerAngles.z);
	}

	// Token: 0x0400020D RID: 525
	private Camera _cameraToLookAt;
}
