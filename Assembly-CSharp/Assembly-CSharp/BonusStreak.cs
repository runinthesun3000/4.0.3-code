using System;
using UnityEngine;

// Token: 0x020002AB RID: 683
public class BonusStreak : MonoBehaviour
{
	// Token: 0x06001395 RID: 5013 RVA: 0x0007CD68 File Offset: 0x0007AF68
	public void Init(string text, BonusStreak.TEXT_SIZE textSize, BonusStreak.TEXT_COLOR textColor)
	{
		UILabel component = base.gameObject.GetComponent<UILabel>();
		component.text = text;
		if (textColor == BonusStreak.TEXT_COLOR.BRIGHT)
		{
			component.color = this._brightColor;
		}
		else
		{
			component.color = this._darkColor;
		}
		if (textSize == BonusStreak.TEXT_SIZE.SMALL)
		{
			base.gameObject.transform.localScale = this._scaleSmall;
		}
		else
		{
			base.gameObject.transform.localScale = this._scaleBig;
		}
	}

	// Token: 0x0400137D RID: 4989
	public Color _darkColor = Color.white;

	// Token: 0x0400137E RID: 4990
	public Color _brightColor = Color.white;

	// Token: 0x0400137F RID: 4991
	public Vector3 _scaleBig = default(Vector3);

	// Token: 0x04001380 RID: 4992
	public Vector3 _scaleSmall = default(Vector3);

	// Token: 0x020002AC RID: 684
	public enum TEXT_SIZE
	{
		// Token: 0x04001382 RID: 4994
		SMALL,
		// Token: 0x04001383 RID: 4995
		LARGE
	}

	// Token: 0x020002AD RID: 685
	public enum TEXT_COLOR
	{
		// Token: 0x04001385 RID: 4997
		DARK,
		// Token: 0x04001386 RID: 4998
		BRIGHT
	}
}
