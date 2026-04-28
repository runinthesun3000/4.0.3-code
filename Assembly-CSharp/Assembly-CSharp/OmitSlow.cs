using System;
using UnityEngine;

// Token: 0x02000214 RID: 532
public class OmitSlow : MonoBehaviour
{
	// Token: 0x06000DD6 RID: 3542 RVA: 0x000517A8 File Offset: 0x0004F9A8
	private void Start()
	{
		if (Misc.IsSlow())
		{
			global::UnityEngine.Object.Destroy(base.renderer);
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				global::UnityEngine.Object.Destroy(renderer);
			}
		}
	}
}
