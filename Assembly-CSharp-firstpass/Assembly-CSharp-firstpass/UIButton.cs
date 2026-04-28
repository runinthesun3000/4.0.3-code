using System;
using UnityEngine;

// Token: 0x02000200 RID: 512
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x06000F0A RID: 3850 RVA: 0x0003F840 File Offset: 0x0003DA40
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			base.OnEnable();
		}
		else
		{
			this.UpdateColor(false, true);
		}
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0003F860 File Offset: 0x0003DA60
	protected override void OnHover(bool isOver)
	{
		if (this.isEnabled)
		{
			base.OnHover(isOver);
		}
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x0003F874 File Offset: 0x0003DA74
	protected override void OnPress(bool isPressed)
	{
		if (this.isEnabled)
		{
			base.OnPress(isPressed);
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0003F888 File Offset: 0x0003DA88
	// (set) Token: 0x06000F0E RID: 3854 RVA: 0x0003F8B0 File Offset: 0x0003DAB0
	public bool isEnabled
	{
		get
		{
			Collider collider = base.collider;
			return collider && collider.enabled;
		}
		set
		{
			Collider collider = base.collider;
			if (!collider)
			{
				return;
			}
			if (collider.enabled != value)
			{
				collider.enabled = value;
				this.UpdateColor(value, false);
			}
		}
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x0003F8EC File Offset: 0x0003DAEC
	public void UpdateColor(bool shouldBeEnabled, bool immediate)
	{
		if (this.tweenTarget)
		{
			Color color = ((!shouldBeEnabled) ? this.disabledColor : base.defaultColor);
			TweenColor tweenColor = TweenColor.Begin(this.tweenTarget, 0.15f, color);
			if (immediate)
			{
				tweenColor.color = color;
				tweenColor.enabled = false;
			}
		}
	}

	// Token: 0x04000891 RID: 2193
	public Color disabledColor = Color.grey;
}
