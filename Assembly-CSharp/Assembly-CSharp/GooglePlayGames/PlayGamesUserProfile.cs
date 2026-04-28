using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames
{
	// Token: 0x02000017 RID: 23
	public class PlayGamesUserProfile : IUserProfile
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x000031E4 File Offset: 0x000013E4
		internal PlayGamesUserProfile()
		{
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000031EC File Offset: 0x000013EC
		public string userName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000031F4 File Offset: 0x000013F4
		public string id
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000031FC File Offset: 0x000013FC
		public bool isFriend
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003200 File Offset: 0x00001400
		public UserState state
		{
			get
			{
				return UserState.Online;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003204 File Offset: 0x00001404
		public Texture2D image
		{
			get
			{
				return null;
			}
		}
	}
}
