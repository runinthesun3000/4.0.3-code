using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001D1 RID: 465
public class MessengerManager : SubSystem
{
	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0004583C File Offset: 0x00043A3C
	// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00045844 File Offset: 0x00043A44
	public int Count { get; set; }

	// Token: 0x06000B6B RID: 2923 RVA: 0x00045850 File Offset: 0x00043A50
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (MessengerManager.<>f__switch$map4 == null)
			{
				MessengerManager.<>f__switch$map4 = new Dictionary<string, int>(2)
				{
					{ "count", 0 },
					{ "sync", 1 }
				};
			}
			int num;
			if (MessengerManager.<>f__switch$map4.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this.FetchCounts();
					}
				}
				else
				{
					this.Count = int.Parse(payload.ToString());
					this.NotifyChanged();
				}
			}
		}
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x000458E4 File Offset: 0x00043AE4
	public override void Initialize(Config config)
	{
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x000458E8 File Offset: 0x00043AE8
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
		this.Count = 0;
		this.FetchCounts();
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x00045900 File Offset: 0x00043B00
	public void LoadMotd(global::EB.Action<Hashtable> callback)
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/motd");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				callback(res.hashtable);
			}
		});
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x00045948 File Offset: 0x00043B48
	public override void Disconnect(bool isLogout)
	{
		this.Count = 0;
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x00045954 File Offset: 0x00043B54
	public void FetchCounts()
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/count");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.Count = (int)res.number;
				this.NotifyChanged();
			}
		});
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x00045990 File Offset: 0x00043B90
	private void NotifyChanged()
	{
		ScreenManager.Instance.BroadcastMessage("OnMessageCountChanged", SendMessageOptions.DontRequireReceiver);
	}
}
