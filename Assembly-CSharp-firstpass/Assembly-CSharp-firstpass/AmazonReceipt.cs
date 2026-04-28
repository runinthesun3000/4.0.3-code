using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000007 RID: 7
public class AmazonReceipt
{
	// Token: 0x06000027 RID: 39 RVA: 0x000028C8 File Offset: 0x00000AC8
	public AmazonReceipt(Hashtable ht)
	{
		this.type = ht["type"].ToString();
		this.token = ht["token"].ToString();
		this.sku = ht["sku"].ToString();
		if (ht.ContainsKey("subscriptionStartDate"))
		{
			this.subscriptionStartDate = ht["subscriptionStartDate"].ToString();
		}
		if (ht.ContainsKey("subscriptionEndDate"))
		{
			this.subscriptionStartDate = ht["subscriptionEndDate"].ToString();
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0000296C File Offset: 0x00000B6C
	public static List<AmazonReceipt> fromArrayList(ArrayList array)
	{
		List<AmazonReceipt> list = new List<AmazonReceipt>();
		foreach (object obj in array)
		{
			Hashtable hashtable = (Hashtable)obj;
			list.Add(new AmazonReceipt(hashtable));
		}
		return list;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x000029E4 File Offset: 0x00000BE4
	public override string ToString()
	{
		return string.Format("<AmazonReceipt> type: {0}, token: {1}, sku: {2}", this.type, this.token, this.sku);
	}

	// Token: 0x04000013 RID: 19
	public string type;

	// Token: 0x04000014 RID: 20
	public string token;

	// Token: 0x04000015 RID: 21
	public string sku;

	// Token: 0x04000016 RID: 22
	public string subscriptionStartDate;

	// Token: 0x04000017 RID: 23
	public string subscriptionEndDate;
}
