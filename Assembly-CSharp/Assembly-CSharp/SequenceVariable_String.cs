using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000176 RID: 374
[MenuItem(Path = "Variables/String", VariableType = typeof(string))]
public class SequenceVariable_String : Variable
{
	// Token: 0x17000102 RID: 258
	// (get) Token: 0x0600078F RID: 1935 RVA: 0x0002C448 File Offset: 0x0002A648
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002C458 File Offset: 0x0002A658
	// (set) Token: 0x06000791 RID: 1937 RVA: 0x0002C490 File Offset: 0x0002A690
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return VariableManager.Instance.GetString(this.Name, this.IntialValue);
			}
			return this._value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (string)value);
			}
			else
			{
				this._value = (string)value;
				base.ValueChanged();
			}
		}
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0002C4D8 File Offset: 0x0002A6D8
	public override void Init()
	{
		this._value = this.IntialValue;
		base.Init();
		if (this.IsGlobal)
		{
			Debug.Log(base.Parent.name, new object[0]);
			Debug.Log("Name: " + this.Name, new object[0]);
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0002C544 File Offset: 0x0002A744
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x04000768 RID: 1896
	[Property]
	public string IntialValue = string.Empty;

	// Token: 0x04000769 RID: 1897
	[Property]
	public string Name = string.Empty;

	// Token: 0x0400076A RID: 1898
	private string _value;
}
