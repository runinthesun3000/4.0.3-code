using System;
using EB;
using UnityEngine;

// Token: 0x02000261 RID: 609
public class CarListItem : MonoBehaviour
{
	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06001056 RID: 4182 RVA: 0x00062920 File Offset: 0x00060B20
	// (set) Token: 0x06001057 RID: 4183 RVA: 0x00062928 File Offset: 0x00060B28
	public CarListItem.CarListItemData itemData { get; private set; }

	// Token: 0x06001058 RID: 4184 RVA: 0x00062934 File Offset: 0x00060B34
	private void Awake()
	{
		this._carNameLabel = Util.GetObjectExactMatch(base.gameObject, "CarName").GetComponent<UILabel>();
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x00062954 File Offset: 0x00060B54
	public void SetCar(CarListItem.CarListItemData data)
	{
		this.itemData = data;
		this._carNameLabel.text = this.itemData.FriendlyName;
		this._carNameLabel.color = ((!this.itemData.Owned) ? this.NotOwnedColor : this.OwnedColor);
	}

	// Token: 0x0400103E RID: 4158
	public Color OwnedColor;

	// Token: 0x0400103F RID: 4159
	public Color NotOwnedColor;

	// Token: 0x04001040 RID: 4160
	private UILabel _carNameLabel;

	// Token: 0x02000262 RID: 610
	public class CarListItemData
	{
		// Token: 0x0600105A RID: 4186 RVA: 0x000629AC File Offset: 0x00060BAC
		public CarListItemData(string name, string friendlyName, bool owned)
		{
			this.CarName = name;
			this.FriendlyName = friendlyName;
			this.Owned = owned;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x000629D4 File Offset: 0x00060BD4
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x000629DC File Offset: 0x00060BDC
		public string FriendlyName { get; private set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x000629E8 File Offset: 0x00060BE8
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x000629F0 File Offset: 0x00060BF0
		public string CarName { get; private set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x000629FC File Offset: 0x00060BFC
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x00062A04 File Offset: 0x00060C04
		public bool Owned { get; private set; }
	}
}
