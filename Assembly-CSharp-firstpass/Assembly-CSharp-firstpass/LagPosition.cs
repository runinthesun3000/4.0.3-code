using System;
using UnityEngine;

// Token: 0x020001F2 RID: 498
[AddComponentMenu("NGUI/Examples/Lag Position")]
public class LagPosition : MonoBehaviour
{
	// Token: 0x06000EDD RID: 3805 RVA: 0x0003E738 File Offset: 0x0003C938
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localPosition;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0003E7A4 File Offset: 0x0003C9A4
	private void OnEnable()
	{
		this.mTrans = base.transform;
		this.mAbsolute = this.mTrans.position;
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0003E7C4 File Offset: 0x0003C9C4
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			Vector3 vector = parent.position + parent.rotation * this.mRelative;
			this.mAbsolute.x = Mathf.Lerp(this.mAbsolute.x, vector.x, Mathf.Clamp01(delta * this.speed.x));
			this.mAbsolute.y = Mathf.Lerp(this.mAbsolute.y, vector.y, Mathf.Clamp01(delta * this.speed.y));
			this.mAbsolute.z = Mathf.Lerp(this.mAbsolute.z, vector.z, Mathf.Clamp01(delta * this.speed.z));
			this.mTrans.position = this.mAbsolute;
		}
	}

	// Token: 0x0400085B RID: 2139
	public int updateOrder;

	// Token: 0x0400085C RID: 2140
	public Vector3 speed = new Vector3(10f, 10f, 10f);

	// Token: 0x0400085D RID: 2141
	public bool ignoreTimeScale;

	// Token: 0x0400085E RID: 2142
	private Transform mTrans;

	// Token: 0x0400085F RID: 2143
	private Vector3 mRelative;

	// Token: 0x04000860 RID: 2144
	private Vector3 mAbsolute;
}
