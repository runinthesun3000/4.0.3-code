using System;
using UnityEngine;

// Token: 0x020002FF RID: 767
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Vortex")]
public class VortexEffect : ImageEffectBase
{
	// Token: 0x060015DC RID: 5596 RVA: 0x0006D000 File Offset: 0x0006B200
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.RenderDistortion(base.material, source, destination, this.angle, this.center, this.radius);
	}

	// Token: 0x04000F9E RID: 3998
	public Vector2 radius = new Vector2(0.4f, 0.4f);

	// Token: 0x04000F9F RID: 3999
	public float angle = 50f;

	// Token: 0x04000FA0 RID: 4000
	public Vector2 center = new Vector2(0.5f, 0.5f);
}
