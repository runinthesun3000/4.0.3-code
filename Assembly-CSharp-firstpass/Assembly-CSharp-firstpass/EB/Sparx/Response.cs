using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001AB RID: 427
	public class Response
	{
		// Token: 0x06000CEB RID: 3307 RVA: 0x00037190 File Offset: 0x00035390
		public Response(Request r)
		{
			this.request = r;
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x000371A0 File Offset: 0x000353A0
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x000371A8 File Offset: 0x000353A8
		public Request request { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x000371B4 File Offset: 0x000353B4
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x000371BC File Offset: 0x000353BC
		public bool sucessful { get; set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000371C8 File Offset: 0x000353C8
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x000371D0 File Offset: 0x000353D0
		public int timeTaken { get; set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000371DC File Offset: 0x000353DC
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000371E4 File Offset: 0x000353E4
		public string text { get; set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000371F0 File Offset: 0x000353F0
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000371F8 File Offset: 0x000353F8
		public object result { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00037204 File Offset: 0x00035404
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0003720C File Offset: 0x0003540C
		public object error { get; set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00037218 File Offset: 0x00035418
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00037220 File Offset: 0x00035420
		public bool fatal { get; set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0003722C File Offset: 0x0003542C
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00037234 File Offset: 0x00035434
		public bool sessionError { get; set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00037240 File Offset: 0x00035440
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x00037248 File Offset: 0x00035448
		public Hashtable hashtable { get; set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00037254 File Offset: 0x00035454
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0003725C File Offset: 0x0003545C
		public ArrayList arrayList { get; set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00037268 File Offset: 0x00035468
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00037270 File Offset: 0x00035470
		public double number { get; set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0003727C File Offset: 0x0003547C
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00037284 File Offset: 0x00035484
		public string str { get; set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00037290 File Offset: 0x00035490
		public string localizedError
		{
			get
			{
				if (this.error == null)
				{
					return string.Empty;
				}
				string text = this.error.ToString();
				string empty = string.Empty;
				if (Localizer.GetString(text, out empty))
				{
					return empty;
				}
				if (text.StartsWith("^"))
				{
					return text.Substring(1);
				}
				return Localizer.GetString("ID_SPARX_ERROR_UNKNOWN");
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x000372F4 File Offset: 0x000354F4
		public int id
		{
			get
			{
				return this.request.id;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00037304 File Offset: 0x00035504
		public string url
		{
			get
			{
				return this.request.url;
			}
		}
	}
}
