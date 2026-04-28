using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002F1 RID: 753
public class BigArrow : MonoBehaviour
{
	// Token: 0x060016A1 RID: 5793 RVA: 0x0009B0A0 File Offset: 0x000992A0
	private IEnumerator Start()
	{
		GameObject prefab = null;
		yield return Assets.LoadAsync(this.arrowAssetPath, typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			prefab = (GameObject)asset;
		});
		this.arrow = (GameObject)global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.parent = base.gameObject.transform;
		}
		else
		{
			GameObject uiPanel = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			this.arrow.transform.parent = uiPanel.transform;
			this.uiCamera = NGUITools.FindCameraForLayer(uiPanel.layer);
		}
		this.arrow.transform.localPosition = Vector3.zero;
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		else
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		this.RefreshArrowProperties();
		global::UnityEngine.Object.DontDestroyOnLoad(this.arrow);
		yield break;
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x0009B0BC File Offset: 0x000992BC
	private void OnClicked(object context)
	{
		if (this.callback != null)
		{
			this.callback();
		}
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x0009B0D4 File Offset: 0x000992D4
	public void SetCallback(global::EB.Action user)
	{
		this.callback = user;
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0009B0E0 File Offset: 0x000992E0
	public void SetUIParent(GameObject go)
	{
		this.uiParent = go;
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x0009B0EC File Offset: 0x000992EC
	private Vector3 WorldToScreen(Vector3 pos)
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(pos);
		return this.uiCamera.ViewportToWorldPoint(vector);
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x0009B114 File Offset: 0x00099314
	private void WorldToScreen(Transform t, Vector3 pos)
	{
		t.position = this.WorldToScreen(pos);
		Vector3 vector = new Vector3((float)((int)t.localPosition.x), (float)((int)t.localPosition.y), 5f);
		t.localPosition = vector;
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x0009B164 File Offset: 0x00099364
	private void RefreshArrowProperties()
	{
		if (this.arrow != null)
		{
			this.amplitude = Tuning.Instance.bigarrow_uiAmplitude;
			this.speed = Tuning.Instance.bigarrow_uiSpeed;
			this.squish = Tuning.Instance.bigarrow_uiSquish;
			if (this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
			}
			else if (this.arrowType == BigArrow.ArrowType.UI)
			{
				this.bounds.y = this.bounds.y - this.arrow.transform.localPosition.y;
				Vector3 vector = new Vector3(0f, 0f, -50f);
				this.arrow.transform.localPosition += vector;
			}
			this.originalScale = this.arrow.transform.localScale;
		}
		this.Update();
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x0009B278 File Offset: 0x00099478
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0009B288 File Offset: 0x00099488
	public void SetArrowType(BigArrow.ArrowType at)
	{
		this.arrowType = at;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x0009B294 File Offset: 0x00099494
	public void SetOffset(float x, float y, float z)
	{
		this.offset = new Vector3(x, y, z);
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x0009B2A4 File Offset: 0x000994A4
	public void SetAngle(float rot)
	{
		this.angle = rot;
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x0009B2B0 File Offset: 0x000994B0
	public void Update()
	{
		if (this.arrow != null)
		{
			this.count = global::UnityEngine.Time.realtimeSinceStartup * this.speed;
			Vector3 zero = Vector3.zero;
			zero.x = -Mathf.Sin(this.angle * 0.0174532924f) * 1f;
			zero.y = Mathf.Cos(this.angle * 0.0174532924f) * 1f;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, this.angle);
			float num = Mathf.Sin(this.count) * this.amplitude;
			float num2 = (1f - Mathf.Sin(this.count)) * this.squish;
			Vector3 zero2 = Vector3.zero;
			zero2.x = num2;
			this.arrow.transform.localScale = this.originalScale + zero2;
			this.animationOffset.x = zero.x * num;
			this.animationOffset.y = zero.y * num;
			if (this.uiParent != null && this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
				this.arrow.transform.localPosition = this.arrow.transform.localPosition + this.animationOffset;
			}
			else
			{
				this.arrow.transform.localPosition = this.offset + this.bounds + this.animationOffset;
			}
		}
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x0009B470 File Offset: 0x00099670
	private void OnDrawGizmos()
	{
		if (this.arrow != null)
		{
			Gizmos.DrawSphere(this.arrow.transform.position, 0.1f);
		}
	}

	// Token: 0x0400170C RID: 5900
	public GameObject arrow;

	// Token: 0x0400170D RID: 5901
	private Vector3 offset = Vector3.zero;

	// Token: 0x0400170E RID: 5902
	private Vector3 animationOffset = Vector3.zero;

	// Token: 0x0400170F RID: 5903
	private Vector3 originalScale = Vector3.zero;

	// Token: 0x04001710 RID: 5904
	private float count;

	// Token: 0x04001711 RID: 5905
	private float speed = 10f;

	// Token: 0x04001712 RID: 5906
	private float amplitude = 0.1f;

	// Token: 0x04001713 RID: 5907
	private float squish = 1f;

	// Token: 0x04001714 RID: 5908
	private Vector3 bounds = Vector3.zero;

	// Token: 0x04001715 RID: 5909
	private float angle;

	// Token: 0x04001716 RID: 5910
	private GameObject uiParent;

	// Token: 0x04001717 RID: 5911
	private global::EB.Action callback;

	// Token: 0x04001718 RID: 5912
	public string arrowAssetPath = string.Empty;

	// Token: 0x04001719 RID: 5913
	private BigArrow.ArrowType arrowType;

	// Token: 0x0400171A RID: 5914
	private Camera uiCamera;

	// Token: 0x020002F2 RID: 754
	public enum ArrowType
	{
		// Token: 0x0400171C RID: 5916
		Unknown,
		// Token: 0x0400171D RID: 5917
		World,
		// Token: 0x0400171E RID: 5918
		UI
	}
}
