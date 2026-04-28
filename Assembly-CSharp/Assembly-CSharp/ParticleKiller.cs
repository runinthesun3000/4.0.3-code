using System;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class ParticleKiller : MonoBehaviour
{
	// Token: 0x06000223 RID: 547 RVA: 0x0000D27C File Offset: 0x0000B47C
	private void LateUpdate()
	{
		if (base.particleSystem != null && !base.particleSystem.IsAlive())
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
