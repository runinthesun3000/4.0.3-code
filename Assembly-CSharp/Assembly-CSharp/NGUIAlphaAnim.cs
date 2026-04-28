using System;
using UnityEngine;

// Token: 0x0200031D RID: 797
public class NGUIAlphaAnim : MonoBehaviour
{
	// Token: 0x060017F7 RID: 6135 RVA: 0x000A4824 File Offset: 0x000A2A24
	private void Update()
	{
		if (this.clip.isPlaying)
		{
			if (this.widget != null && this.widget.alpha > 0.001f && this.widget.alpha < 0.999f)
			{
				this.widget.alpha = this.widget.alpha + 0.0001f;
			}
			if (this.panel != null && this.panel.alpha > 0.001f && this.panel.alpha < 0.999f)
			{
				this.panel.alpha = this.panel.alpha + 0.0001f;
			}
		}
	}

	// Token: 0x040018AE RID: 6318
	public Animation clip;

	// Token: 0x040018AF RID: 6319
	public UIWidget widget;

	// Token: 0x040018B0 RID: 6320
	public UIPanel panel;
}
