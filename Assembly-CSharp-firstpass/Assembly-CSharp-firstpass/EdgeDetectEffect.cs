using System;
using UnityEngine;

// Token: 0x020002F4 RID: 756
[AddComponentMenu("Image Effects/Edge Detection (Color)")]
[ExecuteInEditMode]
public class EdgeDetectEffect : ImageEffectBase
{
	// Token: 0x060015B0 RID: 5552 RVA: 0x0006BEA8 File Offset: 0x0006A0A8
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat("_Treshold", this.threshold * this.threshold);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000F68 RID: 3944
	public float threshold = 0.2f;
}
