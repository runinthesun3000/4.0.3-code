using System;
using UnityEngine;

// Token: 0x020002F6 RID: 758
[AddComponentMenu("Image Effects/Grayscale")]
[ExecuteInEditMode]
public class GrayscaleEffect : ImageEffectBase
{
	// Token: 0x060015BC RID: 5564 RVA: 0x0006C33C File Offset: 0x0006A53C
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture("_RampTex", this.textureRamp);
		base.material.SetFloat("_RampOffset", this.rampOffset);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F73 RID: 3955
	public Texture textureRamp;

	// Token: 0x04000F74 RID: 3956
	public float rampOffset;
}
