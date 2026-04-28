using System;
using EB.Sparx;

namespace EB.IAP.Internal
{
	// Token: 0x020000C9 RID: 201
	internal class ProviderFactory
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0001F630 File Offset: 0x0001D830
		public static Provider Create(Config config)
		{
			if (Device.MobilePlatform == "amazonapp")
			{
				return AmazonProvider.Create(config);
			}
			return GoogleProvider.Create(config);
		}
	}
}
