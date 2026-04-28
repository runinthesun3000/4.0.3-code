using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020001D7 RID: 471
public static class MiniJsonExtensions
{
	// Token: 0x06000E7B RID: 3707 RVA: 0x0003C9BC File Offset: 0x0003ABBC
	public static string toJson(this Hashtable obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x0003C9C4 File Offset: 0x0003ABC4
	public static string toJson(this Dictionary<string, string> obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0003C9CC File Offset: 0x0003ABCC
	public static ArrayList arrayListFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as ArrayList;
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x0003C9DC File Offset: 0x0003ABDC
	public static Hashtable hashtableFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as Hashtable;
	}
}
