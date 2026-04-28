using System;
using System.Collections;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000DF RID: 223
	public class VariableManager : MonoBehaviour
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00023FBC File Offset: 0x000221BC
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00023FC4 File Offset: 0x000221C4
		public static VariableManager Instance { get; private set; }

		// Token: 0x0600071A RID: 1818 RVA: 0x00023FCC File Offset: 0x000221CC
		public void AddNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this._listeners[name] = arrayList;
			}
			arrayList.Remove(node);
			arrayList.Add(node);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00024014 File Offset: 0x00022214
		public void RmvNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				arrayList.Remove(node);
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00024040 File Offset: 0x00022240
		public void Awake()
		{
			VariableManager.Instance = this;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00024048 File Offset: 0x00022248
		public double GetNumber(string name, double defaultV)
		{
			object variable = this.GetVariable(name);
			double num;
			if (variable != null && double.TryParse(variable.ToString(), out num))
			{
				return num;
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00024088 File Offset: 0x00022288
		public string GetString(string name, string defaultV)
		{
			object variable = this.GetVariable(name);
			if (variable != null)
			{
				return variable.ToString();
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x000240B4 File Offset: 0x000222B4
		public virtual object GetVariable(string name)
		{
			return this._values[name];
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x000240C4 File Offset: 0x000222C4
		public void RemoveVariable(string name)
		{
			this._values.Remove(name);
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x000240D4 File Offset: 0x000222D4
		public void SetVariable(string name, object value)
		{
			this._values[name] = value;
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Node node = (Node)obj;
					node.GlobalValueChanged();
				}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00024164 File Offset: 0x00022364
		public void Save(Hashtable data)
		{
			foreach (object obj in this._values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				data[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x000241E0 File Offset: 0x000223E0
		public void Load(Hashtable data)
		{
			this._values = new Hashtable(data);
		}

		// Token: 0x0400043F RID: 1087
		private Hashtable _values = new Hashtable();

		// Token: 0x04000440 RID: 1088
		private Hashtable _listeners = new Hashtable();
	}
}
