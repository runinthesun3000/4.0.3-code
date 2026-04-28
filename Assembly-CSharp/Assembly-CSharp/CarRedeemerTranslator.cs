using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001C6 RID: 454
public class CarRedeemerTranslator : IRedeemerTranslator
{
	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00044B04 File Offset: 0x00042D04
	public List<IRedeemerDisplayMapping> DisplayMappings
	{
		get
		{
			return new List<IRedeemerDisplayMapping>
			{
				new RedeemerDynamicDisplayMapping("car", "*", new Function<string, RedeemerItem>(this.TextureCallback), new Function<string, RedeemerItem>(this.LabelCallback), null, new Color(0.867f, 0.714f, 0f, 1f), new Color(0.867f, 0.714f, 0f, 1f))
			};
		}
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x00044B78 File Offset: 0x00042D78
	private string TextureCallback(RedeemerItem item)
	{
		string text = "ui_thumbnails/";
		string text2 = "car_attribute_" + item.Data;
		return text + text2;
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x00044BA4 File Offset: 0x00042DA4
	private string LabelCallback(RedeemerItem item)
	{
		string text = "car_attribute_" + item.Data;
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text);
		return (carMetaData == null) ? string.Empty : carMetaData.friendlyName;
	}
}
