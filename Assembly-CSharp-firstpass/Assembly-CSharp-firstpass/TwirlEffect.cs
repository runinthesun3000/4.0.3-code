using System;
using UnityEngine;

// Token: 0x020002FE RID: 766
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Twirl")]
public class TwirlEffect : ImageEffectBase
{
	// Token: 0x060015DA RID: 5594 RVA: 0x0006CF94 File Offset: 0x0006B194
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		ImageEffects.RenderDistortion(base.material, source, destination, this.angle, this.center, this.radius);
	}

	// Token: 0x04000F9B RID: 3995
	public Vector2 radius = new Vector2(0.3f, 0.3f);

	// Token: 0x04000F9C RID: 3996
	public float angle = 50f;

	// Token: 0x04000F9D RID: 3997
	public Vector2 center = new Vector2(0.5f, 0.5f);
}
