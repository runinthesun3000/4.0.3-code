using System;
using System.Collections;
using System.Reflection;

namespace EB
{
	// Token: 0x02000045 RID: 69
	public static class AOT
	{
		// Token: 0x0600029B RID: 667 RVA: 0x0000DA08 File Offset: 0x0000BC08
		public static IEnumerator GetEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IEnumerable));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IEnumerator enumerator = null;
			try
			{
				enumerator = (IEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return enumerator;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		public static IDictionaryEnumerator GetDictionaryEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IDictionary));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IDictionaryEnumerator dictionaryEnumerator = null;
			try
			{
				dictionaryEnumerator = (IDictionaryEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return dictionaryEnumerator;
		}
	}
}
