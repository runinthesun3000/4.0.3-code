using System;
using UnityEngine;

// Token: 0x0200023B RID: 571
[AddComponentMenu("NGUI/Internal/Spring Panel")]
[RequireComponent(typeof(UIPanel))]
public class SpringPanel : IgnoreTimeScale
{
	// Token: 0x060010A2 RID: 4258 RVA: 0x0004A098 File Offset: 0x00048298
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIDraggablePanel>();
		this.mTrans = base.transform;
	}

	// Token: 0x060010A3 RID: 4259 RVA: 0x0004A0CC File Offset: 0x000482CC
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this._useWorldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.005f;
			}
		}
		else if (this.mThreshold == 0f)
		{
			this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.005f;
		}
		bool flag = false;
		Vector3 vector = ((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position);
		Vector3 vector2 = NGUIMath.SpringLerp((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position, this.target, this.strength, num);
		if (this.mThreshold >= Vector3.Magnitude(vector2 - this.target))
		{
			vector2 = this.target;
			base.enabled = false;
			flag = true;
		}
		if (this._useWorldSpace)
		{
			this.mTrans.position = vector2;
		}
		else
		{
			this.mTrans.localPosition = vector2;
		}
		Vector3 vector3 = vector2 - vector;
		Vector4 clipRange = this.mPanel.clipRange;
		clipRange.x -= vector3.x;
		clipRange.y -= vector3.y;
		this.mPanel.clipRange = clipRange;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			this.onFinished();
		}
	}

	// Token: 0x060010A4 RID: 4260 RVA: 0x0004A2A4 File Offset: 0x000484A4
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength, bool useWorldSpace = false)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel._useWorldSpace = useWorldSpace;
		if (!springPanel.enabled)
		{
			springPanel.mThreshold = 0f;
			springPanel.enabled = true;
		}
		return springPanel;
	}

	// Token: 0x04000A12 RID: 2578
	public Vector3 target = Vector3.zero;

	// Token: 0x04000A13 RID: 2579
	public float strength = 10f;

	// Token: 0x04000A14 RID: 2580
	public SpringPanel.OnFinished onFinished;

	// Token: 0x04000A15 RID: 2581
	public bool _useWorldSpace;

	// Token: 0x04000A16 RID: 2582
	private UIPanel mPanel;

	// Token: 0x04000A17 RID: 2583
	private Transform mTrans;

	// Token: 0x04000A18 RID: 2584
	private float mThreshold;

	// Token: 0x04000A19 RID: 2585
	private UIDraggablePanel mDrag;

	// Token: 0x0200030E RID: 782
	// (Invoke) Token: 0x06001616 RID: 5654
	public delegate void OnFinished();
}
