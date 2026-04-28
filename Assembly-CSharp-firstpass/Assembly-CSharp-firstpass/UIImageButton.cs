using System;
using UnityEngine;

// Token: 0x0200021D RID: 541
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x06000FAE RID: 4014 RVA: 0x00043AE4 File Offset: 0x00041CE4
	private void OnEnable()
	{
		if (this.target != null)
		{
			this.target.spriteName = ((!UICamera.IsHighlighted(base.gameObject)) ? this.normalSprite : this.hoverSprite);
		}
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x00043B24 File Offset: 0x00041D24
	private void Start()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00043B44 File Offset: 0x00041D44
	private void OnHover(bool isOver)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!isOver) ? this.normalSprite : this.hoverSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x00043B9C File Offset: 0x00041D9C
	private void OnPress(bool pressed)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!pressed) ? this.normalSprite : this.pressedSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x0400095B RID: 2395
	public UISprite target;

	// Token: 0x0400095C RID: 2396
	public string normalSprite;

	// Token: 0x0400095D RID: 2397
	public string hoverSprite;

	// Token: 0x0400095E RID: 2398
	public string pressedSprite;
}
