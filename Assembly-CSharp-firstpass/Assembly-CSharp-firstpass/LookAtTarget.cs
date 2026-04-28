using System;
using UnityEngine;

// Token: 0x020001F5 RID: 501
[AddComponentMenu("NGUI/Examples/Look At Target")]
public class LookAtTarget : MonoBehaviour
{
	// Token: 0x06000EE6 RID: 3814 RVA: 0x0003E9E0 File Offset: 0x0003CBE0
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0003E9F0 File Offset: 0x0003CBF0
	private void LateUpdate()
	{
		if (this.target != null)
		{
			Vector3 vector = this.target.position - this.mTrans.position;
			float magnitude = vector.magnitude;
			if (magnitude > 0.001f)
			{
				Quaternion quaternion = Quaternion.LookRotation(vector);
				this.mTrans.rotation = Quaternion.Slerp(this.mTrans.rotation, quaternion, Mathf.Clamp01(this.speed * Time.deltaTime));
			}
		}
	}

	// Token: 0x04000868 RID: 2152
	public int level;

	// Token: 0x04000869 RID: 2153
	public Transform target;

	// Token: 0x0400086A RID: 2154
	public float speed = 8f;

	// Token: 0x0400086B RID: 2155
	private Transform mTrans;
}
