using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000095 RID: 149
	public static class Time
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00018C28 File Offset: 0x00016E28
		public static bool Valid
		{
			get
			{
				return Time._offset > 0;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00018C34 File Offset: 0x00016E34
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00018C3C File Offset: 0x00016E3C
		public static int Now
		{
			get
			{
				return Time.GetNow();
			}
			set
			{
				Time.SetNow(value);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00018C44 File Offset: 0x00016E44
		private static int GetNow()
		{
			if (!Time.Valid)
			{
				return Time.ToPosixTime(DateTime.UtcNow);
			}
			int num;
			try
			{
				num = Mathf.FloorToInt(Time.realtimeSinceStartup) + Time._offset;
			}
			catch
			{
				num = Time.ToPosixTime(DateTime.UtcNow);
			}
			return num;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00018CB4 File Offset: 0x00016EB4
		public static int Since(DateTime dt)
		{
			int num = (int)(DateTime.Now - dt).TotalSeconds;
			return Mathf.Max(0, num);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00018CE0 File Offset: 0x00016EE0
		public static int Since(int t)
		{
			return Mathf.Max(0, Time.Now - t);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00018CF0 File Offset: 0x00016EF0
		private static void SetNow(int value)
		{
			Time._offset = value - Mathf.FloorToInt(Time.realtimeSinceStartup);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00018D04 File Offset: 0x00016F04
		public static int ToPosixTime(DateTime time)
		{
			return (int)(time - Time._epoc).TotalSeconds;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00018D28 File Offset: 0x00016F28
		public static DateTime FromPosixTime(int time)
		{
			return Time._epoc + TimeSpan.FromSeconds((double)time);
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00018D3C File Offset: 0x00016F3C
		public static float deltaTime
		{
			get
			{
				return Time.deltaTime;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00018D44 File Offset: 0x00016F44
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00018D4C File Offset: 0x00016F4C
		public static float timeScale
		{
			get
			{
				return Time.timeScale;
			}
			set
			{
				Time.timeScale = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00018D54 File Offset: 0x00016F54
		public static float realtimeSinceStartup
		{
			get
			{
				return Time.realtimeSinceStartup;
			}
		}

		// Token: 0x040002CC RID: 716
		private static int _offset = -1;

		// Token: 0x040002CD RID: 717
		private static DateTime _epoc = new DateTime(1970, 1, 1);
	}
}
