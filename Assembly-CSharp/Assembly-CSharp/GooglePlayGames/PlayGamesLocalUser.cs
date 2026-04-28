using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000014 RID: 20
	public class PlayGamesLocalUser : PlayGamesUserProfile, IUserProfile, ILocalUser
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00002954 File Offset: 0x00000B54
		internal PlayGamesLocalUser(PlayGamesPlatform plaf)
		{
			this.mPlatform = plaf;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00002964 File Offset: 0x00000B64
		public void Authenticate(Action<bool> callback)
		{
			this.mPlatform.Authenticate(callback);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00002974 File Offset: 0x00000B74
		public void Authenticate(Action<bool> callback, bool silent)
		{
			this.mPlatform.Authenticate(callback, silent);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002984 File Offset: 0x00000B84
		public void LoadFriends(Action<bool> callback)
		{
			if (callback != null)
			{
				callback(false);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002994 File Offset: 0x00000B94
		public IUserProfile[] friends
		{
			get
			{
				return new IUserProfile[0];
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000299C File Offset: 0x00000B9C
		public bool authenticated
		{
			get
			{
				return this.mPlatform.IsAuthenticated();
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000029AC File Offset: 0x00000BAC
		public bool underage
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000029B0 File Offset: 0x00000BB0
		public new string userName
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetUserDisplayName();
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000029E0 File Offset: 0x00000BE0
		public new string id
		{
			get
			{
				return (!this.authenticated) ? string.Empty : this.mPlatform.GetUserId();
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A10 File Offset: 0x00000C10
		public new bool isFriend
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002A14 File Offset: 0x00000C14
		public new UserState state
		{
			get
			{
				return UserState.Online;
			}
		}

		// Token: 0x04000046 RID: 70
		private PlayGamesPlatform mPlatform;
	}
}
