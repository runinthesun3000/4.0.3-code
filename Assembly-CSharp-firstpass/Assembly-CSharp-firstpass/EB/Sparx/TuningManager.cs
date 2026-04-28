using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EB.Sparx
{
	// Token: 0x0200018B RID: 395
	public class TuningManager : SubSystem
	{
		// Token: 0x06000BA6 RID: 2982 RVA: 0x000335BC File Offset: 0x000317BC
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x000335C0 File Offset: 0x000317C0
		public override void Connect()
		{
			this.Refresh();
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000335C8 File Offset: 0x000317C8
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x000335CC File Offset: 0x000317CC
		public void Refresh()
		{
			Request request = base.Hub.ApiEndPoint.Get("/tuning");
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					this.OnRefresh(string.Empty, res.arrayList);
				}
				else
				{
					this.OnRefresh(res.localizedError, null);
				}
			});
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00033610 File Offset: 0x00031810
		private void OnRefresh(string error, ArrayList data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			base.State = SubSystemState.Connected;
			this._data.Clear();
			foreach (object obj in data)
			{
				Hashtable hashtable = (Hashtable)obj;
				Dot.DeepCopy(hashtable, this._data);
			}
			Debug.Log("Got data: " + JSON.Stringify(this._data), new object[0]);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x000336C8 File Offset: 0x000318C8
		public void Apply(object instance, FieldInfo field, string name)
		{
			if (field.FieldType.IsPrimitive || field.FieldType == typeof(string))
			{
				object obj = Dot.Find(name, this._data);
				if (obj != null)
				{
					obj = Convert.ChangeType(obj, field.FieldType);
					if (obj != null)
					{
						field.SetValue(instance, obj);
					}
				}
			}
			else if (field.FieldType.IsEnum)
			{
				object obj2 = Dot.Find(name, this._data);
				if (obj2 != null)
				{
					obj2 = Enum.Parse(field.FieldType, obj2.ToString(), true);
					if (obj2 != null)
					{
						field.SetValue(instance, obj2);
					}
				}
			}
			else if (field.FieldType.IsArray || field.FieldType.IsSubclassOf(typeof(IList)))
			{
				IList list = (IList)field.GetValue(instance);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						string text = name + '.' + i;
						object obj3 = Dot.Find(text, this._data);
						if (obj3 != null)
						{
							object obj4 = list[i];
							if (obj4 != null)
							{
								if (obj4.GetType() == typeof(string))
								{
									list[i] = obj3.ToString();
								}
								else if (obj4.GetType().IsPrimitive)
								{
									obj3 = Convert.ChangeType(obj3, obj4.GetType());
									if (obj3 != null)
									{
										list[i] = obj3;
									}
								}
								else
								{
									this.Apply(obj4, text);
								}
							}
						}
					}
				}
			}
			else if (field.FieldType.IsClass)
			{
				Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(field.FieldType);
				if (classInfo != null)
				{
					object value = field.GetValue(instance);
					if (value != null)
					{
						this.Apply(value, name + "." + StringUtil.SafeKey(field.Name));
					}
				}
			}
			else if (instance != null)
			{
				Serialization.CachedClassInfo classInfo2 = Serialization.GetClassInfo(instance.GetType());
				if (classInfo2 != null)
				{
					this.Apply(instance, name);
				}
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000338F4 File Offset: 0x00031AF4
		public void Apply(object instance, string name)
		{
			if (instance == null)
			{
				return;
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(instance.GetType());
			if (classInfo != null)
			{
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					string text = name + "." + StringUtil.SafeKey(keyValuePair.Key);
					this.Apply(instance, keyValuePair.Value, text);
				}
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00033994 File Offset: 0x00031B94
		public string GetString(string name, string defaultValue)
		{
			return Dot.String(name, this._data, defaultValue);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000339A4 File Offset: 0x00031BA4
		public int GetInt(string name, int defaultValue)
		{
			return Dot.Integer(name, this._data, defaultValue);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000339B4 File Offset: 0x00031BB4
		public bool GetBool(string name, bool defaultValue)
		{
			return Dot.Bool(name, this._data, defaultValue);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000339C4 File Offset: 0x00031BC4
		public float GetFloat(string name, float defaultValue)
		{
			return Dot.Single(name, this._data, defaultValue);
		}

		// Token: 0x040006AD RID: 1709
		private Hashtable _data = new Hashtable();
	}
}
