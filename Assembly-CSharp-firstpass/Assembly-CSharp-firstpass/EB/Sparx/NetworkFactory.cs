using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200019C RID: 412
	public static class NetworkFactory
	{
		// Token: 0x06000C5B RID: 3163 RVA: 0x00035F50 File Offset: 0x00034150
		public static void Register(string scheme, Type type)
		{
			NetworkFactory._types.Add(scheme, type);
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00035F60 File Offset: 0x00034160
		public static Network Create(string url)
		{
			Uri uri = new Uri(url);
			Type type = null;
			if (NetworkFactory._types.TryGetValue(uri.Scheme, out type))
			{
				return (Network)Activator.CreateInstance(type);
			}
			throw new Exception("Uknown network type: " + uri.Scheme);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00035FB0 File Offset: 0x000341B0
		public static void Unregister(string scheme)
		{
			NetworkFactory._types.Remove(scheme);
		}

		// Token: 0x04000705 RID: 1797
		private static Dictionary<string, Type> _types = new Dictionary<string, Type>();
	}
}
