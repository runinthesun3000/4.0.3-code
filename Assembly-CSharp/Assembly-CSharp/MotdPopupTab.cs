using System;
using EB;
using UnityEngine;

// Token: 0x0200029C RID: 668
public class MotdPopupTab : MonoBehaviour
{
	// Token: 0x060012E4 RID: 4836 RVA: 0x00077CE0 File Offset: 0x00075EE0
	private void Awake()
	{
		this._sprite = Util.GetObjectExactMatch(base.gameObject, "dot").GetComponent<UIWidget>();
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x00077D00 File Offset: 0x00075F00
	public void Enable()
	{
		this._sprite.alpha = 1f;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x00077D14 File Offset: 0x00075F14
	public void Disable()
	{
		this._sprite.alpha = this.spriteAlpha;
	}

	// Token: 0x040012F9 RID: 4857
	private UIWidget _sprite;

	// Token: 0x040012FA RID: 4858
	public float spriteAlpha = 0.2f;
}
