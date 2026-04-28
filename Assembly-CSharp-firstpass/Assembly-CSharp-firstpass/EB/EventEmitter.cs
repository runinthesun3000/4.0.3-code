using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000067 RID: 103
	public class EventEmitter : IDisposable
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x000125CC File Offset: 0x000107CC
		public virtual void Dispose()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0001261C File Offset: 0x0001081C
		private EventEmitter.Handle Add(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this._events[name] = arrayList;
				}
				arrayList.Add(cb);
			}
			return new EventEmitter.Handle
			{
				C = cb,
				P = this,
				N = name
			};
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000126B4 File Offset: 0x000108B4
		private void Call(string name, params object[] pars)
		{
			ArrayList tmp = this._tmp;
			lock (tmp)
			{
				this._tmp.Clear();
				Hashtable events = this._events;
				lock (events)
				{
					ArrayList arrayList = (ArrayList)this._events[name];
					if (arrayList != null)
					{
						foreach (object obj in arrayList)
						{
							this._tmp.Add(obj);
						}
					}
					else
					{
						Debug.Log("EE: no handlers for " + name, new object[0]);
					}
				}
				foreach (object obj2 in this._tmp)
				{
					Delegate @delegate = (Delegate)obj2;
					@delegate.DynamicInvoke(pars);
				}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00012830 File Offset: 0x00010A30
		public void Clear()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00012880 File Offset: 0x00010A80
		public void RemoveAll(string name)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					arrayList.Clear();
				}
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000128E0 File Offset: 0x00010AE0
		public void Remove(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					if (!arrayList.Contains(cb))
					{
						Debug.LogError("Warning callback not found for name: " + name, new object[0]);
					}
					arrayList.Remove(cb);
				}
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012964 File Offset: 0x00010B64
		public void Remove(EventEmitter.Handle handle)
		{
			this.Remove(handle.N, handle.C);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0001297C File Offset: 0x00010B7C
		public EventEmitter.Handle On(string name, Action callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00012988 File Offset: 0x00010B88
		public EventEmitter.Handle On<Arg1>(string name, Action<Arg1> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012994 File Offset: 0x00010B94
		public EventEmitter.Handle On<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000129A0 File Offset: 0x00010BA0
		public EventEmitter.Handle On<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x000129AC File Offset: 0x00010BAC
		public EventEmitter.Handle Once(string name, Action callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action(delegate
			{
				h.Clear();
				callback();
			}));
			return h;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x000129F4 File Offset: 0x00010BF4
		public EventEmitter.Handle Once<Arg1>(string name, Action<Arg1> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1>(delegate(Arg1 arg1)
			{
				h.Clear();
				callback(arg1);
			}));
			return h;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00012A3C File Offset: 0x00010C3C
		public EventEmitter.Handle Once<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2>(delegate(Arg1 arg1, Arg2 arg2)
			{
				h.Clear();
				callback(arg1, arg2);
			}));
			return h;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00012A84 File Offset: 0x00010C84
		public EventEmitter.Handle Once<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2, Arg3>(delegate(Arg1 arg1, Arg2 arg2, Arg3 arg3)
			{
				h.Clear();
				callback(arg1, arg2, arg3);
			}));
			return h;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00012ACC File Offset: 0x00010CCC
		public void Emit(string name)
		{
			this.Call(name, new object[0]);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00012ADC File Offset: 0x00010CDC
		public void Emit<Arg1>(string name, Arg1 arg1)
		{
			this.Call(name, new object[] { arg1 });
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00012AF4 File Offset: 0x00010CF4
		public void Emit<Arg1, Arg2>(string name, Arg1 arg1, Arg2 arg2)
		{
			this.Call(name, new object[] { arg1, arg2 });
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00012B18 File Offset: 0x00010D18
		public void Emit<Arg1, Arg2, Arg3>(string name, Arg1 arg1, Arg2 arg2, Arg3 arg3)
		{
			this.Call(name, new object[] { arg1, arg2, arg3 });
		}

		// Token: 0x0400020A RID: 522
		private Hashtable _events = new Hashtable();

		// Token: 0x0400020B RID: 523
		private ArrayList _tmp = new ArrayList(16);

		// Token: 0x02000068 RID: 104
		public struct Handle
		{
			// Token: 0x060003F5 RID: 1013 RVA: 0x00012B44 File Offset: 0x00010D44
			public void Clear()
			{
				if (this.P != null)
				{
					this.P.Remove(this.N, this.C);
					this.P = null;
				}
			}

			// Token: 0x0400020C RID: 524
			public Delegate C;

			// Token: 0x0400020D RID: 525
			public EventEmitter P;

			// Token: 0x0400020E RID: 526
			public string N;
		}
	}
}
