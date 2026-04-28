using System;
using UnityEngine;

// Token: 0x0200020B RID: 523
[AddComponentMenu("NGUI/Interaction/Button Sound")]
public class UIButtonSound : MonoBehaviour
{
	// Token: 0x06000F49 RID: 3913 RVA: 0x00040964 File Offset: 0x0003EB64
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonSound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonSound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x000409B8 File Offset: 0x0003EBB8
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonSound.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonSound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x00040A0C File Offset: 0x0003EC0C
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonSound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x040008D1 RID: 2257
	public AudioClip audioClip;

	// Token: 0x040008D2 RID: 2258
	public UIButtonSound.Trigger trigger;

	// Token: 0x040008D3 RID: 2259
	public float volume = 1f;

	// Token: 0x040008D4 RID: 2260
	public float pitch = 1f;

	// Token: 0x0200020C RID: 524
	public enum Trigger
	{
		// Token: 0x040008D6 RID: 2262
		OnClick,
		// Token: 0x040008D7 RID: 2263
		OnMouseOver,
		// Token: 0x040008D8 RID: 2264
		OnMouseOut,
		// Token: 0x040008D9 RID: 2265
		OnPress,
		// Token: 0x040008DA RID: 2266
		OnRelease
	}
}
