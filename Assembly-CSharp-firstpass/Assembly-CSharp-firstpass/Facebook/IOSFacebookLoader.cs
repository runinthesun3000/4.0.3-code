using System;

namespace Facebook
{
	// Token: 0x020001C9 RID: 457
	public class IOSFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00039D28 File Offset: 0x00037F28
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<IOSFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
