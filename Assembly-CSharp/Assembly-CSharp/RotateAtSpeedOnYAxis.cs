using System;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class RotateAtSpeedOnYAxis : MonoBehaviour
{
	// Token: 0x06000295 RID: 661 RVA: 0x0000F530 File Offset: 0x0000D730
	private void Start()
	{
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000F534 File Offset: 0x0000D734
	private void Update()
	{
		base.gameObject.transform.Rotate(new Vector3(0f, Time.deltaTime * this.rotateSpeed, 0f));
	}

	// Token: 0x0400020E RID: 526
	public float rotateSpeed = 1f;
}
