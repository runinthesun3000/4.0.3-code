using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000057 RID: 87
public class LookAtCameraAndScale : MonoBehaviour
{
	// Token: 0x0600028A RID: 650 RVA: 0x0000F1AC File Offset: 0x0000D3AC
	private void Start()
	{
		base.StartCoroutine("Initialize");
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0000F1BC File Offset: 0x0000D3BC
	private IEnumerator Initialize()
	{
		while (!this._initialized)
		{
			this.SetMainCamera();
			this._origScale = base.transform.localScale;
			this._startingDistance = Vector3.Magnitude(this._cameraToLookAt.transform.position - base.transform.position);
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x0000F1D8 File Offset: 0x0000D3D8
	private void SetMainCamera()
	{
		if (GameObject.Find("Main Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Main Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0000F22C File Offset: 0x0000D42C
	private void SetDirectorCamera()
	{
		if (GameObject.Find("Director Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Director Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0000F280 File Offset: 0x0000D480
	private void Update()
	{
		if (this._initialized && this._cameraToLookAt != null)
		{
			if (this._cameraToLookAt.enabled)
			{
				if (this._cameraToLookAt.gameObject.active)
				{
					base.transform.LookAt(Vector3.Lerp(this._lastLookAtPosition, this._cameraToLookAt.transform.position, Time.deltaTime * 5f));
					float num = Mathf.Pow(Vector3.Magnitude(this._cameraToLookAt.transform.position - base.transform.position) / this._startingDistance, this._scaleFactor);
					base.transform.localScale = this._origScale * num;
				}
				if (this._cameraToLookAt.name == "Main Camera")
				{
					base.transform.localEulerAngles = new Vector3(base.transform.localEulerAngles.x, 90f, base.transform.localEulerAngles.z);
				}
				else
				{
					base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, 180f + this._cameraToLookAt.transform.eulerAngles.y, base.transform.eulerAngles.z);
				}
			}
			else
			{
				this.SetDirectorCamera();
			}
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x04000207 RID: 519
	private float _scaleFactor = 1.2f;

	// Token: 0x04000208 RID: 520
	private Camera _cameraToLookAt;

	// Token: 0x04000209 RID: 521
	private bool _initialized;

	// Token: 0x0400020A RID: 522
	private float _startingDistance;

	// Token: 0x0400020B RID: 523
	private Vector3 _origScale;

	// Token: 0x0400020C RID: 524
	private Vector3 _lastLookAtPosition;
}
