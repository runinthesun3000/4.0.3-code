using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class HUDFPS : MonoBehaviour
{
	// Token: 0x060001CC RID: 460 RVA: 0x00008864 File Offset: 0x00006A64
	private void Start()
	{
		this.timeleft = this.updateInterval;
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00008874 File Offset: 0x00006A74
	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			float num = this.accum / (float)this.frames;
			if (num >= 30f)
			{
				if (num < 10f)
				{
				}
				this.timeleft = this.updateInterval;
				this.accum = 0f;
				this.frames = 0;
			}
		}
	}

	// Token: 0x040000E1 RID: 225
	public float updateInterval = 0.5f;

	// Token: 0x040000E2 RID: 226
	private float accum;

	// Token: 0x040000E3 RID: 227
	private int frames;

	// Token: 0x040000E4 RID: 228
	private float timeleft;
}
