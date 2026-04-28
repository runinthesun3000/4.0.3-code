using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002E6 RID: 742
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x06001544 RID: 5444 RVA: 0x00069C5C File Offset: 0x00067E5C
		public ZlibException()
		{
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00069C64 File Offset: 0x00067E64
		public ZlibException(string s)
			: base(s)
		{
		}
	}
}
