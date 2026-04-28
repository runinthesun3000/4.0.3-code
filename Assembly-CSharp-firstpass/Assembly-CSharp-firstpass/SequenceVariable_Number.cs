using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Variables/Number", VariableType = typeof(float))]
public class SequenceVariable_Number : Variable
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000780 RID: 1920 RVA: 0x00025BD4 File Offset: 0x00023DD4
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000781 RID: 1921 RVA: 0x00025BE4 File Offset: 0x00023DE4
	// (set) Token: 0x06000782 RID: 1922 RVA: 0x00025C44 File Offset: 0x00023E44
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return (float)VariableManager.Instance.GetNumber(this.Name, (double)this.IntialValue);
			}
			float? value = this._value;
			return (value == null) ? this.IntialValue : value.Value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (float)value);
			}
			else
			{
				this._value = new float?((float)value);
				base.ValueChanged();
			}
		}
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x00025C94 File Offset: 0x00023E94
	public override void Init()
	{
		base.Init();
		if (this.IsGlobal)
		{
			Debug.LogWarning("SequenceVariable_Number Sequence: " + base.Parent.name + " Name:" + this.Name, new object[0]);
			if (VariableManager.Instance == null)
			{
				Debug.LogWarning("SEQUENCE VAR MANAGER IS NULL!", new object[0]);
			}
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x00025D10 File Offset: 0x00023F10
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x00025D40 File Offset: 0x00023F40
	[Entry]
	public void Inc()
	{
		this.Value = (float)this.Value + 1f;
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x00025D60 File Offset: 0x00023F60
	[Entry]
	public void Dec()
	{
		this.Value = (float)this.Value - 1f;
	}

	// Token: 0x040004BF RID: 1215
	[Property]
	public float IntialValue;

	// Token: 0x040004C0 RID: 1216
	[Property]
	public string Name = string.Empty;

	// Token: 0x040004C1 RID: 1217
	private float? _value;
}
