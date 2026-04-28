using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;

namespace EB.Sparx
{
	// Token: 0x02000189 RID: 393
	public class TelemetryManager : SubSystem, Updatable
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x000331C8 File Offset: 0x000313C8
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x000331D0 File Offset: 0x000313D0
		public static int UserLevel { get; set; }

		// Token: 0x06000B97 RID: 2967 RVA: 0x000331D8 File Offset: 0x000313D8
		public override void Initialize(Config config)
		{
			TelemetryManager.UserLevel = 1;
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x000331F4 File Offset: 0x000313F4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000331F8 File Offset: 0x000313F8
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("tele", base.Hub.LoginManager.LoginData, null);
			TelemetryManager._flushInterval = Dot.Single("interval", hashtable, TelemetryManager._flushInterval);
			TelemetryManager._flushTimer = ((TelemetryManager._buffer.Count <= 0) ? TelemetryManager._flushInterval : 0f);
			ArrayList arrayList = Dot.Array("filter", hashtable, null);
			if (arrayList != null)
			{
				TelemetryManager._filter.Clear();
				foreach (object obj in arrayList)
				{
					TelemetryManager._filter.Add(obj.ToString());
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x000332E4 File Offset: 0x000314E4
		public void Update()
		{
			TelemetryManager._flushTimer -= Time.deltaTime;
			if (TelemetryManager._flushTimer < 0f)
			{
				this.Flush();
			}
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0003330C File Offset: 0x0003150C
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.Flush();
			}
			TelemetryManager._buffer.Clear();
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00033324 File Offset: 0x00031524
		private static bool IsFiltered(string name)
		{
			foreach (string text in TelemetryManager._filter)
			{
				if (name.StartsWith(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00033398 File Offset: 0x00031598
		public static void Event(string name, int value, object eventData)
		{
			TelemetryManager.EventInternal(Time.Now, name, value, eventData);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000333A8 File Offset: 0x000315A8
		private static void EventInternal(int time, string name, int value, object eventData)
		{
			name = StringUtil.SafeKey(name);
			if (TelemetryManager.IsFiltered(name))
			{
				Debug.Log("filtering out event " + name, new object[0]);
				return;
			}
			Debug.Log(string.Concat(new object[] { "Event: ", name, " ", value }), new object[0]);
			TelemetryManager._buffer.Push(new object[]
			{
				time,
				name,
				value,
				TelemetryManager.UserLevel,
				eventData
			});
			if (TelemetryManager._flushTimer < 0f)
			{
				TelemetryManager._flushTimer = 0.5f;
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00033464 File Offset: 0x00031664
		public void Flush()
		{
			if (TelemetryManager._buffer.Count > 0 && base.Hub.State == HubState.Connected)
			{
				object[] array = TelemetryManager._buffer.ToArray();
				TelemetryManager._buffer.Clear();
				Request request = this._ep.Post("/telemetry");
				request.AddData("events", array);
				this._ep.Service(request, delegate(Response r)
				{
				});
				TelemetryManager._flushTimer = TelemetryManager._flushInterval;
			}
			else
			{
				TelemetryManager._flushTimer = 1f;
			}
		}

		// Token: 0x040006A5 RID: 1701
		public static TelemetryManager.GetPremiumAccountType getPremiumAccountType;

		// Token: 0x040006A6 RID: 1702
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x040006A7 RID: 1703
		private static List<string> _filter = new List<string>();

		// Token: 0x040006A8 RID: 1704
		private static float _flushInterval = 60f;

		// Token: 0x040006A9 RID: 1705
		private static float _flushTimer = 0f;

		// Token: 0x040006AA RID: 1706
		private EndPoint _ep;

		// Token: 0x02000304 RID: 772
		// (Invoke) Token: 0x060015EE RID: 5614
		public delegate string GetPremiumAccountType();
	}
}
