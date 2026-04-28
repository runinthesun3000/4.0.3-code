using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000123 RID: 291
	public class GameManagerAPI : IDisposable
	{
		// Token: 0x0600080B RID: 2059 RVA: 0x00028058 File Offset: 0x00026258
		public GameManagerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00028074 File Offset: 0x00026274
		public void DisconnectEndPoints()
		{
			Coroutines.NextFrame(delegate
			{
				foreach (KeyValuePair<string, EndPoint> keyValuePair in this._masterServerEndpoints)
				{
					keyValuePair.Value.Dispose();
				}
				this._masterServerEndpoints.Clear();
			});
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00028088 File Offset: 0x00026288
		private EndPoint GetEndPoint(MasterServer server)
		{
			EndPoint endPoint;
			if (this._masterServerEndpoints.TryGetValue(server.EndPoint, out endPoint))
			{
				return endPoint;
			}
			endPoint = server.CreateEndPoint();
			this._masterServerEndpoints.Add(server.EndPoint, endPoint);
			return endPoint;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000280CC File Offset: 0x000262CC
		public MasterServer[] ParseMasterServers(ArrayList arrayList)
		{
			List<MasterServer> list = new List<MasterServer>();
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					list.Add(new MasterServer(obj));
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00028148 File Offset: 0x00026348
		public void GetMasterServers(Action<string, MasterServer[]> callback)
		{
			Request request = this._api.Get("/master/list");
			this._api.Service(request, delegate(Response r)
			{
				if (r.sucessful)
				{
					callback(null, this.ParseMasterServers(r.arrayList));
				}
				else
				{
					callback(r.localizedError, null);
				}
			});
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00028194 File Offset: 0x00026394
		public void PingMasterServer(MasterServer server, Action<string, MasterServer> callback)
		{
			QosProbe qosProbe = new QosProbe(4, 2000, 128, server.Hostname, server.PingPort);
			qosProbe.OnComplete += delegate
			{
				Debug.Log("Probes complete " + qosProbe.AvgPing, new object[0]);
				server.Ping = qosProbe.AvgPing;
				if (qosProbe.Data != null && qosProbe.Data.Length > 0)
				{
					try
					{
						string @string = Encoding.GetString(qosProbe.Data);
						object obj2 = JSON.Parse(@string);
						server.GameCount = Dot.Integer("g", obj2, 0);
						server.PlayerCount = Dot.Integer("p", obj2, 0);
					}
					catch
					{
					}
				}
				callback(null, server);
				qosProbe.Dispose();
			};
			qosProbe.OnError += delegate(string obj)
			{
				callback(obj, server);
				qosProbe.Dispose();
			};
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00028210 File Offset: 0x00026410
		public void JoinGame(MasterServer server, long gameId, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("joinGame", new ArrayList { gameId, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00028268 File Offset: 0x00026468
		public void FindPrivateGame(string name, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/push/key-get");
			request.AddData("key", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000282B8 File Offset: 0x000264B8
		public void ResetServer(MasterServer server, int maxPlayers, Hashtable attributes, Hashtable playerAttributes, string privateKey, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("resetServer", new ArrayList
			{
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", attributes },
					{ "private", privateKey }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002833C File Offset: 0x0002653C
		public void ListGames(MasterServer server, Hashtable attributes, Action<string, MasterServerGame[]> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("listGames", new ArrayList { attributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("List Games Error:" + err, new object[0]);
					callback(err, null);
					return;
				}
				List<MasterServerGame> list = new List<MasterServerGame>();
				ArrayList arrayList = (ArrayList)obj;
				foreach (object obj2 in arrayList)
				{
					list.Add(new MasterServerGame(obj2));
				}
				callback(null, list.ToArray());
			});
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00028384 File Offset: 0x00026584
		public void FindGame(MasterServer server, Hashtable queryAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("find", new ArrayList { queryAttributes, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000283D8 File Offset: 0x000265D8
		public void FindOrCreateGame(MasterServer server, Hashtable queryAttributes, int maxPlayers, Hashtable resetAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("findOrCreate", new ArrayList
			{
				queryAttributes,
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", resetAttributes }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00028458 File Offset: 0x00026658
		public void Dispose()
		{
			foreach (EndPoint endPoint in this._masterServerEndpoints.Values)
			{
				endPoint.Dispose();
			}
			this._masterServerEndpoints.Clear();
		}

		// Token: 0x0400051E RID: 1310
		private EndPoint _api;

		// Token: 0x0400051F RID: 1311
		private Dictionary<string, EndPoint> _masterServerEndpoints = new Dictionary<string, EndPoint>();
	}
}
