using System;
using UnityEngine;

// Token: 0x020002F8 RID: 760
public class UIButtonRollover : MonoBehaviour
{
	// Token: 0x060016DF RID: 5855 RVA: 0x0009CE20 File Offset: 0x0009B020
	private void Start()
	{
		this._defaultSpriteName = this.Sprite.spriteName;
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x0009CE34 File Offset: 0x0009B034
	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			this.Sprite.spriteName = this._rolloverSpriteName;
		}
		else
		{
			this.Sprite.spriteName = this._defaultSpriteName;
		}
	}

	// Token: 0x04001766 RID: 5990
	private string _defaultSpriteName;

	// Token: 0x04001767 RID: 5991
	public string _rolloverSpriteName;

	// Token: 0x04001768 RID: 5992
	public UISprite Sprite;
}
