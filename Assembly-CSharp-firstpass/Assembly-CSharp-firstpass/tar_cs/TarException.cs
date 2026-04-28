using System;

namespace tar_cs
{
	// Token: 0x020002CD RID: 717
	public class TarException : Exception
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x00061264 File Offset: 0x0005F464
		public TarException(string message)
			: base(message)
		{
		}
	}
}
