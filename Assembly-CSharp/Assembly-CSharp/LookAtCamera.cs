using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000056 RID: 86
public class LookAtCamera : MonoBehaviour
{
	// Token: 0x06000285 RID: 645 RVA: 0x0000F058 File Offset: 0x0000D258
	private void Start()
	{
		base.StartCoroutine("Initialize");
	}

	// Token: 0x06000286 RID: 646 RVA: 0x0000F068 File Offset: 0x0000D268
	private IEnumerator Initialize()
	{
		while (!this._initialized)
		{
			this.SetCamera();
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0000F084 File Offset: 0x0000D284
	private void SetCamera()
	{
		if (GameObject.Find("Director Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Director Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
		}
		else if (GameObject.Find("Main Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Main Camera").camera;
			this._initialized = true;
		}
		else if (GameObject.Find("MainCamera") != null)
		{
			this._cameraToLookAt = GameObject.Find("MainCamera").camera;
			this._initialized = true;
		}
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0000F130 File Offset: 0x0000D330
	private void Update()
	{
		if (this._initialized && this._cameraToLookAt != null)
		{
			if (this._cameraToLookAt.gameObject.active)
			{
				base.transform.LookAt(this._cameraToLookAt.transform);
			}
		}
		else
		{
			this._initialized = false;
			this.SetCamera();
		}
	}

	// Token: 0x04000205 RID: 517
	private Camera _cameraToLookAt;

	// Token: 0x04000206 RID: 518
	private bool _initialized;
}
