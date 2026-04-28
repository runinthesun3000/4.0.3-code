using System;

namespace Facebook
{
	// Token: 0x020001B4 RID: 436
	public class AndroidFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x00038684 File Offset: 0x00036884
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<AndroidFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
