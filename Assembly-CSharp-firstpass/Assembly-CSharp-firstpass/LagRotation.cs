using System;
using UnityEngine;

// Token: 0x020001F3 RID: 499
[AddComponentMenu("NGUI/Examples/Lag Rotation")]
public class LagRotation : MonoBehaviour
{
	// Token: 0x06000EE1 RID: 3809 RVA: 0x0003E8C8 File Offset: 0x0003CAC8
	private void Start()
	{
		this.mTrans = base.transform;
		this.mRelative = this.mTrans.localRotation;
		this.mAbsolute = this.mTrans.rotation;
		if (this.ignoreTimeScale)
		{
			UpdateManager.AddCoroutine(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
		else
		{
			UpdateManager.AddLateUpdate(this, this.updateOrder, new UpdateManager.OnUpdate(this.CoroutineUpdate));
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x0003E944 File Offset: 0x0003CB44
	private void CoroutineUpdate(float delta)
	{
		Transform parent = this.mTrans.parent;
		if (parent != null)
		{
			this.mAbsolute = Quaternion.Slerp(this.mAbsolute, parent.rotation * this.mRelative, delta * this.speed);
			this.mTrans.rotation = this.mAbsolute;
		}
	}

	// Token: 0x04000861 RID: 2145
	public int updateOrder;

	// Token: 0x04000862 RID: 2146
	public float speed = 10f;

	// Token: 0x04000863 RID: 2147
	public bool ignoreTimeScale;

	// Token: 0x04000864 RID: 2148
	private Transform mTrans;

	// Token: 0x04000865 RID: 2149
	private Quaternion mRelative;

	// Token: 0x04000866 RID: 2150
	private Quaternion mAbsolute;
}
