using System;
using EB;
using UnityEngine;

// Token: 0x020001DA RID: 474
[AddComponentMenu("NGUI/Examples/Equip Items")]
public class EquipItems : MonoBehaviour
{
	// Token: 0x06000E89 RID: 3721 RVA: 0x0003CBAC File Offset: 0x0003ADAC
	private void Start()
	{
		if (this.itemIDs != null && this.itemIDs.Length > 0)
		{
			InvEquipment invEquipment = base.GetComponent<InvEquipment>();
			if (invEquipment == null)
			{
				invEquipment = base.gameObject.AddComponent<InvEquipment>();
			}
			int num = 12;
			int i = 0;
			int num2 = this.itemIDs.Length;
			while (i < num2)
			{
				int num3 = this.itemIDs[i];
				InvBaseItem invBaseItem = InvDatabase.FindByID(num3);
				if (invBaseItem != null)
				{
					invEquipment.Equip(new InvGameItem(num3, invBaseItem)
					{
						quality = (InvGameItem.Quality)global::UnityEngine.Random.Range(0, num),
						itemLevel = NGUITools.RandomRange(invBaseItem.minItemLevel, invBaseItem.maxItemLevel)
					});
				}
				else
				{
					global::EB.Debug.LogWarning("Can't resolve the item ID of " + num3, new object[0]);
				}
				i++;
			}
		}
		global::UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040007EF RID: 2031
	public int[] itemIDs;
}
