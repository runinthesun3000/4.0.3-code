using System;
using UnityEngine;

// Token: 0x020002FD RID: 765
[AddComponentMenu("Image Effects/Sepia Tone")]
[ExecuteInEditMode]
public class SepiaToneEffect : ImageEffectBase
{
	// Token: 0x060015D8 RID: 5592 RVA: 0x0006CF44 File Offset: 0x0006B144
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, base.material);
	}
}
