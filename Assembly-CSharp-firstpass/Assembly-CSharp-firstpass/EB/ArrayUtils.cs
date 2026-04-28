using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x02000046 RID: 70
	public static class ArrayUtils
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000DBE8 File Offset: 0x0000BDE8
		public static string Join(object list, char separator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			IEnumerator enumerator = AOT.GetEnumerator(list);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj != null)
					{
						if (flag)
						{
							stringBuilder.Append(separator);
						}
						stringBuilder.Append(obj.ToString());
						flag = true;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000DC4C File Offset: 0x0000BE4C
		public static List<T> Map<O, T>(List<O> list, Function<T, O> pred) where T : class
		{
			List<T> list2 = new List<T>(list.Count);
			foreach (O o in list)
			{
				T t = pred(o);
				if (t != null)
				{
					list2.Add(t);
				}
			}
			return list2;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		public static List<T> ToList<T>(object array)
		{
			List<T> list = new List<T>();
			IEnumerator enumerator = AOT.GetEnumerator(array);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					list.Add((T)((object)obj));
				}
			}
			return list;
		}
	}
}
