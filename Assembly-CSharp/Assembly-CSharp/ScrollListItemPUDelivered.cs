using System;
using UnityEngine;

// Token: 0x02000326 RID: 806
public class ScrollListItemPUDelivered : ScrollListItem
{
	// Token: 0x0600183B RID: 6203 RVA: 0x000A5AE4 File Offset: 0x000A3CE4
	public void SetParameters(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, int upgradeLevel)
	{
		if (this._iconTexture == null || this._upgradeName == null || this._previousUpgLvl == null || this._upgLvl == null)
		{
			return;
		}
		this._upgradeName.text = "ID_UI_PERF_UPGRADE_" + engineUpgradeCategory.ToString();
		this._previousUpgLvl.text = (upgradeLevel - 1).ToString();
		this._upgLvl.text = upgradeLevel.ToString();
		this._iconTexture.spriteName = engineUpgradeCategory.ToString().ToLower() + "_small";
		this._iconTexture.MakePixelPerfect();
		this._iconTexture.transform.localScale = this._iconTexture.transform.localScale * 0.5f;
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x0600183C RID: 6204 RVA: 0x000A5BD8 File Offset: 0x000A3DD8
	public Vector2 Size
	{
		get
		{
			if (this._boxCollider == null)
			{
				return Vector2.zero;
			}
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x000A5C28 File Offset: 0x000A3E28
	public override void OnScrollItemClicked()
	{
	}

	// Token: 0x040018EB RID: 6379
	public UISprite _iconTexture;

	// Token: 0x040018EC RID: 6380
	public UILabel _upgradeName;

	// Token: 0x040018ED RID: 6381
	public UILabel _previousUpgLvl;

	// Token: 0x040018EE RID: 6382
	public UILabel _upgLvl;

	// Token: 0x040018EF RID: 6383
	public BoxCollider _boxCollider;
}
