using System;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class TachometerColorChanger : MonoBehaviour
{
	// Token: 0x06001635 RID: 5685 RVA: 0x00097B34 File Offset: 0x00095D34
	private void Start()
	{
		if (base.gameObject.GetComponent<UISprite>() != null)
		{
			this.sprite = base.gameObject.GetComponent<UISprite>();
			this.OriginalSpriteName = this.sprite.spriteName;
		}
		if (base.gameObject.GetComponent<UILabel>() != null)
		{
			this.label = base.gameObject.GetComponent<UILabel>();
			this.OriginalColor = this.label.color;
		}
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x00097BB4 File Offset: 0x00095DB4
	public void UpdateTint(Color newColor, float angleMin, float angleMax)
	{
		if (this.Angle >= angleMin && this.Angle <= angleMax)
		{
			if (this.sprite != null)
			{
				if (newColor == Color.green)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "green_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "green_pin_long";
					}
				}
				else if (newColor == Color.red)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "red_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "red_pin_long";
					}
				}
			}
			if (this.label != null)
			{
				if (newColor == Color.green)
				{
					this.label.color = this.GreenColor;
				}
				else if (newColor == Color.red)
				{
					this.label.color = this.RedColor;
				}
			}
		}
		else
		{
			if (this.sprite != null && this.sprite.spriteName != this.OriginalSpriteName)
			{
				this.sprite.spriteName = this.OriginalSpriteName;
			}
			if (this.label != null && this.label.color != this.OriginalColor)
			{
				this.label.color = this.OriginalColor;
			}
		}
	}

	// Token: 0x04001679 RID: 5753
	private UISprite sprite;

	// Token: 0x0400167A RID: 5754
	private UILabel label;

	// Token: 0x0400167B RID: 5755
	public float Angle;

	// Token: 0x0400167C RID: 5756
	public Color OriginalColor = Color.white;

	// Token: 0x0400167D RID: 5757
	public string OriginalSpriteName;

	// Token: 0x0400167E RID: 5758
	private Color RedColor = new Color(0.784313738f, 0.196078435f, 0.196078435f, 1f);

	// Token: 0x0400167F RID: 5759
	private Color GreenColor = new Color(0.498039216f, 0.870588243f, 0.164705887f, 1f);
}
