using System;
using System.Reflection;
using EB;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class AudioEventAttach : MonoBehaviour
{
	// Token: 0x06000241 RID: 577 RVA: 0x0000DBC4 File Offset: 0x0000BDC4
	private void Start()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		if (this._sourceInstance != null && !string.IsNullOrEmpty(this._delegateName))
		{
			FieldInfo field = this._sourceInstance.GetType().GetField(this._delegateName);
			if (field == null)
			{
				global::EB.Debug.LogWarning("COULD NOT FIND THE SPECIFIED DELEGATE " + this._delegateName, new object[0]);
			}
			else
			{
				MethodInfo method = base.GetType().GetMethod("OnEvent", BindingFlags.Instance | BindingFlags.NonPublic);
				Delegate @delegate = Delegate.CreateDelegate(field.FieldType, this, method);
				field.SetValue(this._sourceInstance, @delegate);
			}
		}
		else
		{
			global::EB.Debug.LogWarning(string.Concat(new object[] { "The source instance or delegate name could not be used to attach an AudioEvent : ", this._sourceInstance, ", ", this._delegateName }), new object[0]);
		}
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000DCA8 File Offset: 0x0000BEA8
	private void OnEvent()
	{
		this._audioEmitter.Play(this._toPlay);
	}

	// Token: 0x04000198 RID: 408
	public MonoBehaviour _sourceInstance;

	// Token: 0x04000199 RID: 409
	public string _delegateName;

	// Token: 0x0400019A RID: 410
	public AudioEvent _toPlay;

	// Token: 0x0400019B RID: 411
	private AudioEmitter _audioEmitter;
}
