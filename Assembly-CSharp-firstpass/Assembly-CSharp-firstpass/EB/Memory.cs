using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB
{
	// Token: 0x0200007D RID: 125
	public static class Memory
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600046B RID: 1131 RVA: 0x000160EC File Offset: 0x000142EC
		// (remove) Token: 0x0600046C RID: 1132 RVA: 0x00016104 File Offset: 0x00014304
		public static event Action OnBreach;

		// Token: 0x0600046D RID: 1133 RVA: 0x0001611C File Offset: 0x0001431C
		private static Memory.TypeInfo GetTypeInfo(Type type)
		{
			Dictionary<Type, Memory.TypeInfo> types = Memory._types;
			Memory.TypeInfo typeInfo;
			lock (types)
			{
				if (!Memory._types.TryGetValue(type, out typeInfo))
				{
					typeInfo = new Memory.TypeInfo(type);
					Memory._types[type] = typeInfo;
				}
			}
			return typeInfo;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016184 File Offset: 0x00014384
		public static void Lock(object instance)
		{
			Memory.Lock(instance, false);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00016190 File Offset: 0x00014390
		public static void Lock(object instance, bool deep)
		{
			if (instance == null)
			{
				return;
			}
			Memory.Locked locked = new Memory.Locked();
			locked.instance = instance;
			locked.info = Memory.GetTypeInfo(instance.GetType());
			locked.deep = deep;
			locked.hash = locked.info.GetHash(instance, locked.deep);
			List<Memory.Locked> locked2 = Memory._locked;
			lock (locked2)
			{
				Memory._locked.Add(locked);
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00016220 File Offset: 0x00014420
		public static void Unlock(object instance)
		{
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				Memory._locked.RemoveAll((Memory.Locked obj) => obj.instance == instance);
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016288 File Offset: 0x00014488
		public static void Update(int maxItems)
		{
			if (Memory.Breach)
			{
				return;
			}
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				maxItems = Mathf.Min(maxItems, Memory._locked.Count);
				for (int i = 0; i < maxItems; i++)
				{
					Memory._index = (Memory._index + 1) % Memory._locked.Count;
					Memory.Locked locked2 = Memory._locked[Memory._index];
					if (locked2.instance == null)
					{
						Memory._locked[Memory._index] = Memory._locked[Memory._locked.Count - 1];
						Memory._locked.RemoveAt(Memory._locked.Count - 1);
					}
					else
					{
						byte[] hash = locked2.info.GetHash(locked2.instance, locked2.deep);
						for (int j = 0; j < hash.Length; j++)
						{
							if (hash[j] != locked2.hash[j])
							{
								Memory.Breach = true;
								Debug.LogError(string.Concat(new object[]
								{
									"Breach detected! for object ",
									locked2.instance,
									" ",
									Encoding.ToHexString(hash, 0),
									" != ",
									Encoding.ToHexString(locked2.hash, 0)
								}), new object[0]);
								if (Memory.OnBreach != null)
								{
									Memory.OnBreach();
								}
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000295 RID: 661
		private static Dictionary<Type, Memory.TypeInfo> _types = new Dictionary<Type, Memory.TypeInfo>();

		// Token: 0x04000296 RID: 662
		private static List<Memory.Locked> _locked = new List<Memory.Locked>();

		// Token: 0x04000297 RID: 663
		private static int _index = 0;

		// Token: 0x04000298 RID: 664
		public static SafeBool Breach = false;

		// Token: 0x0200007E RID: 126
		private class TypeInfo
		{
			// Token: 0x06000472 RID: 1138 RVA: 0x00016428 File Offset: 0x00014628
			public TypeInfo(Type type)
			{
				FieldInfo[] array = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.GetCustomAttributes(typeof(UncheckedAttribute), true).Length == 0)
					{
						this.fields.Add(fieldInfo);
					}
				}
			}

			// Token: 0x06000473 RID: 1139 RVA: 0x00016490 File Offset: 0x00014690
			private void Hash(Digest digest, object value, bool deep)
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (type.IsArray || value is IList)
					{
						IEnumerator enumerator = AOT.GetEnumerator(value);
						if (enumerator != null)
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								this.Hash(digest, obj, deep);
							}
						}
					}
					else if (value is IDictionary)
					{
						IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(value);
						if (dictionaryEnumerator != null)
						{
							while (dictionaryEnumerator.MoveNext())
							{
								this.Hash(digest, dictionaryEnumerator.Key, deep);
								this.Hash(digest, dictionaryEnumerator.Value, deep);
							}
						}
					}
					else if (type == typeof(int))
					{
						digest.Update(BitConverter.GetBytes((int)value));
					}
					else if (type == typeof(uint))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(bool))
					{
						digest.Update(BitConverter.GetBytes((bool)value));
					}
					else if (type == typeof(ushort))
					{
						digest.Update(BitConverter.GetBytes((ushort)value));
					}
					else if (type == typeof(short))
					{
						digest.Update(BitConverter.GetBytes((short)value));
					}
					else if (type == typeof(float))
					{
						digest.Update(BitConverter.GetBytes((float)value));
					}
					else if (type == typeof(double))
					{
						digest.Update(BitConverter.GetBytes((double)value));
					}
					else if (type == typeof(ulong))
					{
						digest.Update(BitConverter.GetBytes((ulong)value));
					}
					else if (type == typeof(long))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(string))
					{
						digest.Update(Encoding.GetBytes((string)value));
					}
					else if (type.IsEnum)
					{
						digest.Update(BitConverter.GetBytes(Convert.ToInt32(value)));
					}
					else if (type.IsClass && deep)
					{
						Memory.TypeInfo typeInfo = Memory.GetTypeInfo(type);
						typeInfo._GetHash(digest, value, deep);
					}
				}
			}

			// Token: 0x06000474 RID: 1140 RVA: 0x00016704 File Offset: 0x00014904
			private void _GetHash(Digest digest, object instance, bool deep)
			{
				foreach (FieldInfo fieldInfo in this.fields)
				{
					object value = fieldInfo.GetValue(instance);
					this.Hash(digest, value, deep);
				}
			}

			// Token: 0x06000475 RID: 1141 RVA: 0x00016774 File Offset: 0x00014974
			public byte[] GetHash(object instance, bool deep)
			{
				Digest digest = Digest.FNV64();
				this._GetHash(digest, instance, deep);
				return digest.Final();
			}

			// Token: 0x0400029A RID: 666
			public List<FieldInfo> fields = new List<FieldInfo>();
		}

		// Token: 0x0200007F RID: 127
		private class Locked
		{
			// Token: 0x0400029B RID: 667
			public object instance;

			// Token: 0x0400029C RID: 668
			public Memory.TypeInfo info;

			// Token: 0x0400029D RID: 669
			public byte[] hash;

			// Token: 0x0400029E RID: 670
			public bool deep;
		}
	}
}
