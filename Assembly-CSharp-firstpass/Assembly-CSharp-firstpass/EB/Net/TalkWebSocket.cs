using System;
using System.Collections;
using System.IO;

namespace EB.Net
{
	// Token: 0x020000D3 RID: 211
	public class TalkWebSocket : WebSocket
	{
		// Token: 0x0600067C RID: 1660 RVA: 0x0002060C File Offset: 0x0001E80C
		public TalkWebSocket()
		{
			this._nextId = 1;
			base.OnMessage += this.MessageHandler;
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600067D RID: 1661 RVA: 0x00020644 File Offset: 0x0001E844
		// (remove) Token: 0x0600067E RID: 1662 RVA: 0x00020660 File Offset: 0x0001E860
		public event Action<string, ArrayList, Action<string, object>> OnRPC;

		// Token: 0x0600067F RID: 1663 RVA: 0x0002067C File Offset: 0x0001E87C
		public override void Dispose()
		{
			base.Dispose();
			this._callbacks.Clear();
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00020690 File Offset: 0x0001E890
		public void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			int num = 0;
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				num = this._nextId++;
				this._callbacks[num] = callback;
			}
			this.SendMsg(new object[] { 0, num, name, args });
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00020720 File Offset: 0x0001E920
		protected override void Error(string error)
		{
			Hashtable callbacks = this._callbacks;
			Hashtable callbacks2;
			lock (callbacks)
			{
				callbacks2 = this._callbacks;
				this._callbacks = new Hashtable();
			}
			foreach (object obj in callbacks2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("Doing Error Callbacks", new object[0]);
				Action<string, object> action = (Action<string, object>)dictionaryEntry.Value;
				action(error, null);
			}
			base.Error(error);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x000207F8 File Offset: 0x0001E9F8
		private void MessageHandler(string message)
		{
			try
			{
				object obj = JSON.Parse(message);
				if (obj is ArrayList)
				{
					ArrayList arrayList = obj as ArrayList;
					if (arrayList.Count != 4)
					{
						throw new IOException("Invalid message: " + message);
					}
					Debug.Log("<-N " + message, new object[0]);
					int num = (int)((double)arrayList[0]);
					int id = (int)((double)arrayList[1]);
					if (num == 0)
					{
						string text = arrayList[2] as string;
						ArrayList arrayList2 = arrayList[3] as ArrayList;
						Action<string, object> action = delegate(string error, object result)
						{
							this.SendMsg(new object[] { 1, id, error, result });
						};
						if (this.OnRPC != null)
						{
							this.OnRPC(text, arrayList2, action);
						}
						else
						{
							action("no handler for rpc", null);
						}
					}
					else
					{
						if (num != 1)
						{
							throw new IOException("Unknown message type " + num);
						}
						object obj2 = arrayList[2];
						string text2 = ((obj2 == null) ? null : obj2.ToString());
						object obj3 = arrayList[3];
						object obj4 = null;
						Hashtable callbacks = this._callbacks;
						lock (callbacks)
						{
							obj4 = this._callbacks[id];
							this._callbacks.Remove(id);
						}
						if (obj4 != null)
						{
							((Action<string, object>)obj4)(text2, obj3);
						}
						else
						{
							Debug.LogError("Callback missing for id " + id, new object[0]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.Error("wstalk exception: " + ex);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00020A0C File Offset: 0x0001EC0C
		private void SendMsg(object data)
		{
			string text = JSON.Stringify(data);
			Debug.Log("->N " + text, new object[0]);
			base.SendUTF8(text);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00020A40 File Offset: 0x0001EC40
		protected override void DidClose(WebSocket.Impl impl)
		{
			base.DidClose(impl);
			ArrayList arrayList = new ArrayList();
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				foreach (object obj in this._callbacks.Values)
				{
					arrayList.Add(obj);
				}
				this._callbacks.Clear();
			}
			foreach (object obj2 in arrayList)
			{
				Action<string, object> action = (Action<string, object>)obj2;
				if (action != null)
				{
					action("Lost connection", null);
				}
			}
		}

		// Token: 0x040003DA RID: 986
		private const int TYPE_CALL = 0;

		// Token: 0x040003DB RID: 987
		private const int TYPE_RESULT = 1;

		// Token: 0x040003DC RID: 988
		private int _nextId;

		// Token: 0x040003DD RID: 989
		private Hashtable _callbacks = new Hashtable();
	}
}
