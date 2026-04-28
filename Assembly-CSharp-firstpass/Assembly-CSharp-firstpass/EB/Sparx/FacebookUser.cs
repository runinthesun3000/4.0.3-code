using System;

namespace EB.Sparx
{
	// Token: 0x020001A6 RID: 422
	public class FacebookUser
	{
		// Token: 0x06000CB6 RID: 3254 RVA: 0x00036C7C File Offset: 0x00034E7C
		public FacebookUser(string fbId)
		{
			this.FacebookId = fbId;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x00036C8C File Offset: 0x00034E8C
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x00036C94 File Offset: 0x00034E94
		public Id UserId { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x00036CA0 File Offset: 0x00034EA0
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x00036CA8 File Offset: 0x00034EA8
		public string FacebookId { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x00036CB4 File Offset: 0x00034EB4
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x00036CBC File Offset: 0x00034EBC
		public string FirstName { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x00036CC8 File Offset: 0x00034EC8
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x00036CD0 File Offset: 0x00034ED0
		public string LastName { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00036CDC File Offset: 0x00034EDC
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x00036CE4 File Offset: 0x00034EE4
		public string Email { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x00036CF0 File Offset: 0x00034EF0
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x00036CF8 File Offset: 0x00034EF8
		public string Locale { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x00036D04 File Offset: 0x00034F04
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x00036D0C File Offset: 0x00034F0C
		public bool IsAppUser { get; private set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00036D18 File Offset: 0x00034F18
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x00036D20 File Offset: 0x00034F20
		public string GameCenterId { get; private set; }

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00036D2C File Offset: 0x00034F2C
		public void Update(object data)
		{
			this.UserId = new Id(Dot.Find("uid", data));
			this.FirstName = Dot.String("first_name", data, this.FirstName);
			this.LastName = Dot.String("last_name", data, this.LastName);
			this.IsAppUser = Dot.Bool("is_app_user", data, this.IsAppUser);
			this.Email = Dot.String("email", data, string.Empty);
			this.Locale = Dot.String("locale", data, string.Empty);
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00036DC0 File Offset: 0x00034FC0
		public string GetImageUrl(FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + this.FacebookId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00036DF0 File Offset: 0x00034FF0
		public static string GetImageUrlForUser(string fbId, FacebookUser.ImageType type)
		{
			return "https://graph.facebook.com/" + fbId + "/picture?return_ssl_resources=1&type=" + type.ToString();
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00036E10 File Offset: 0x00035010
		public static string GetImageUrlForUser(string fbId, int width, int height)
		{
			return string.Concat(new string[]
			{
				"https://graph.facebook.com/",
				fbId,
				"/picture?return_ssl_resources=1&width=",
				width.ToString(),
				"&height=",
				height.ToString()
			});
		}

		// Token: 0x020001A7 RID: 423
		public enum ImageType
		{
			// Token: 0x04000733 RID: 1843
			square,
			// Token: 0x04000734 RID: 1844
			small,
			// Token: 0x04000735 RID: 1845
			normal,
			// Token: 0x04000736 RID: 1846
			large
		}
	}
}
