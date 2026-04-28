using System;
using UnityEngine;

// Token: 0x020002ED RID: 749
public class TextureFade : MonoBehaviour
{
	// Token: 0x06001665 RID: 5733 RVA: 0x000990C4 File Offset: 0x000972C4
	public void HideTexture()
	{
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.fade = false;
		}
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x000990FC File Offset: 0x000972FC
	public void SetTexture(UITexture t)
	{
		this.tex = t;
		if (this.tex != null)
		{
			this.tex.alpha = 0f;
			this.alpha = 0f;
			this.fade = true;
		}
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00099144 File Offset: 0x00097344
	private void Update()
	{
		if (this.fade)
		{
			this.alpha += Time.deltaTime * this.speedMult;
			if (this.alpha >= 1f)
			{
				this.alpha = 1f;
			}
			this.tex.alpha = this.alpha;
		}
	}

	// Token: 0x040016B3 RID: 5811
	public UITexture tex;

	// Token: 0x040016B4 RID: 5812
	private bool fade;

	// Token: 0x040016B5 RID: 5813
	private float alpha;

	// Token: 0x040016B6 RID: 5814
	private float speedMult = 2f;
}
