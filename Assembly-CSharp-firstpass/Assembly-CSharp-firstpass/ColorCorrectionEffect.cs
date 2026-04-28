using System;
using UnityEngine;

// Token: 0x020002F2 RID: 754
[AddComponentMenu("Image Effects/Color Correction (Ramp)")]
[ExecuteInEditMode]
public class ColorCorrectionEffect : ImageEffectBase
{
	// Token: 0x060015A4 RID: 5540 RVA: 0x0006BA6C File Offset: 0x00069C6C
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture("_RampTex", this.textureRamp);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F5A RID: 3930
	public Texture textureRamp;
}
