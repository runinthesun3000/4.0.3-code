using System;
using UnityEngine;

// Token: 0x02000045 RID: 69
public class TextureSwapper : MonoBehaviour
{
	// Token: 0x0600022A RID: 554 RVA: 0x0000D4C0 File Offset: 0x0000B6C0
	private void Start()
	{
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000D4C4 File Offset: 0x0000B6C4
	private void Update()
	{
		this.currentTimer += Time.deltaTime;
		if (this.currentTimer >= this.timeToSwitch)
		{
			this.firstFrame = !this.firstFrame;
			if (this.firstFrame)
			{
				base.renderer.material.SetTexture("_MainTex", this.frame1);
			}
			else
			{
				base.renderer.material.SetTexture("_MainTex", this.frame2);
			}
			this.currentTimer = 0f;
		}
	}

	// Token: 0x04000172 RID: 370
	public Texture2D frame1;

	// Token: 0x04000173 RID: 371
	public Texture2D frame2;

	// Token: 0x04000174 RID: 372
	public float timeToSwitch = 2f;

	// Token: 0x04000175 RID: 373
	private float currentTimer;

	// Token: 0x04000176 RID: 374
	private bool firstFrame = true;
}
