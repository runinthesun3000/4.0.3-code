using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000005 RID: 5
public static class ArrayListExtensions
{
	// Token: 0x06000023 RID: 35 RVA: 0x00002700 File Offset: 0x00000900
	public static List<T> ToList<T>(this ArrayList arrayList)
	{
		List<T> list = new List<T>(arrayList.Count);
		foreach (object obj in arrayList)
		{
			T t = (T)((object)obj);
			list.Add(t);
		}
		return list;
	}
}
