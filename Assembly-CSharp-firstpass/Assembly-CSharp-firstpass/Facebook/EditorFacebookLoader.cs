using System;

namespace Facebook
{
	// Token: 0x020001B8 RID: 440
	public class EditorFacebookLoader : FB.CompiledFacebookLoader
	{
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00038DD8 File Offset: 0x00036FD8
		protected override IFacebook fb
		{
			get
			{
				return FBComponentFactory.GetComponent<EditorFacebook>(IfNotExist.AddNew);
			}
		}
	}
}
