using System;

namespace EB.Sparx
{
	// Token: 0x02000122 RID: 290
	public class GameCenterAPI
	{
		// Token: 0x06000809 RID: 2057 RVA: 0x00027FEC File Offset: 0x000261EC
		public GameCenterAPI(EndPoint ep)
		{
			this._ep = ep;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00027FFC File Offset: 0x000261FC
		public void SetGameCenterId(string gameCenterId, string gameCenterName, Action<string> callback)
		{
			Request request = this._ep.Post("/gamecenter/id");
			request.AddData("gcid", gameCenterId);
			request.AddData("gcname", gameCenterName);
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(result.localizedError);
				}
			});
		}

		// Token: 0x0400051D RID: 1309
		private EndPoint _ep;
	}
}
