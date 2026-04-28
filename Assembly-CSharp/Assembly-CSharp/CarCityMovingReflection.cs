using System;
using UnityEngine;

// Token: 0x02000034 RID: 52
public class CarCityMovingReflection : MonoBehaviour
{
	// Token: 0x060001BF RID: 447 RVA: 0x000087E0 File Offset: 0x000069E0
	private void Start()
	{
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x000087E4 File Offset: 0x000069E4
	private void Update()
	{
		base.renderer.material.SetFloat("_SpeedZ", this.mainSpeed * Time.time);
	}

	// Token: 0x040000E0 RID: 224
	public float mainSpeed;
}
