using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000006 RID: 6
public class AmazonItem
{
	// Token: 0x06000024 RID: 36 RVA: 0x00002778 File Offset: 0x00000978
	public AmazonItem(Hashtable ht)
	{
		this.description = ht["description"].ToString();
		this.type = ht["type"].ToString();
		this.price = ht["price"].ToString();
		this.sku = ht["sku"].ToString();
		this.smallIconUrl = ht["smallIconUrl"].ToString();
		this.title = ht["title"].ToString();
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00002810 File Offset: 0x00000A10
	public static List<AmazonItem> fromArrayList(ArrayList array)
	{
		List<AmazonItem> list = new List<AmazonItem>();
		foreach (object obj in array)
		{
			Hashtable hashtable = (Hashtable)obj;
			list.Add(new AmazonItem(hashtable));
		}
		return list;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002888 File Offset: 0x00000A88
	public override string ToString()
	{
		return string.Format("<AmazonItem> type: {0}, sku: {1}, price: {2}, title: {3}, description: {4}", new object[] { this.type, this.sku, this.price, this.title, this.description });
	}

	// Token: 0x0400000D RID: 13
	public string description;

	// Token: 0x0400000E RID: 14
	public string type;

	// Token: 0x0400000F RID: 15
	public string price;

	// Token: 0x04000010 RID: 16
	public string sku;

	// Token: 0x04000011 RID: 17
	public string smallIconUrl;

	// Token: 0x04000012 RID: 18
	public string title;
}
