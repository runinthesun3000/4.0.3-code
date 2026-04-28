using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200012E RID: 302
	public class Config
	{
		// Token: 0x04000535 RID: 1333
		public string ApiEndpoint = string.Empty;

		// Token: 0x04000536 RID: 1334
		public Key ApiKey;

		// Token: 0x04000537 RID: 1335
		public int ApiKeepAlive = 60;

		// Token: 0x04000538 RID: 1336
		public Language Locale = Language.English;

		// Token: 0x04000539 RID: 1337
		public bool LoadLocalizer = true;

		// Token: 0x0400053A RID: 1338
		public bool BackgroundOnPause = true;

		// Token: 0x0400053B RID: 1339
		public bool UsePush = true;

		// Token: 0x0400053C RID: 1340
		public SaveLoadManagerConfig SaveLoadConfig = new SaveLoadManagerConfig();

		// Token: 0x0400053D RID: 1341
		public PushManagerConfig PushManagerConfig = new PushManagerConfig();

		// Token: 0x0400053E RID: 1342
		public LoginConfig LoginConfig = new LoginConfig();

		// Token: 0x0400053F RID: 1343
		public GameManagerConfig GameManagerConfig = new GameManagerConfig();

		// Token: 0x04000540 RID: 1344
		public InventoryConfig InventoryConfig = new InventoryConfig();

		// Token: 0x04000541 RID: 1345
		public WalletConfig WalletConfig = new WalletConfig();

		// Token: 0x04000542 RID: 1346
		public GameCenterConfig GameCenterConfig = new GameCenterConfig();

		// Token: 0x04000543 RID: 1347
		public FacebookConfig FacebookConfig = new FacebookConfig();

		// Token: 0x04000544 RID: 1348
		public AppiraterConfig AppiraterConfig = new AppiraterConfig();

		// Token: 0x04000545 RID: 1349
		public GachaConfig GachaConfig = new GachaConfig();

		// Token: 0x04000546 RID: 1350
		public MOTDConfig MOTDConfig = new MOTDConfig();

		// Token: 0x04000547 RID: 1351
		public Type HubType = typeof(SparxHub);

		// Token: 0x04000548 RID: 1352
		public List<Type> GameComponents = new List<Type>();

		// Token: 0x04000549 RID: 1353
		public ApplicationPauseListener AppPauseListener;
	}
}
