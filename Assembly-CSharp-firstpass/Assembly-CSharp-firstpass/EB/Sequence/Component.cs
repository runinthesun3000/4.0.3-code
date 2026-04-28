using System;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000DD RID: 221
	public class Component : MonoBehaviour
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x00023478 File Offset: 0x00021678
		public EB.Sequence.Serialization.Node FindById(int id)
		{
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				if (node.id == id)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000234F0 File Offset: 0x000216F0
		public void Clear()
		{
			this.Nodes.Clear();
			this.Links.Clear();
			this.NextId = 1;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00023510 File Offset: 0x00021710
		public EB.Sequence.Serialization.Node AddNode(Type type, bool addToNodes = true)
		{
			EB.Sequence.Serialization.Node node = Utils.CreateSerializationNode(type, this.NextId++);
			if (addToNodes)
			{
				this.Nodes.Add(node);
			}
			return node;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00023548 File Offset: 0x00021748
		public EB.Sequence.Serialization.Node AddNode(EB.Sequence.Serialization.Node node)
		{
			node.id = this.NextId++;
			this.Nodes.Add(node);
			return node;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002357C File Offset: 0x0002177C
		public void RemoveNode(int nodeId)
		{
			EB.Sequence.Serialization.Node node = this.FindById(nodeId);
			if (node != null)
			{
				this.Nodes.Remove(node);
				this.Links.RemoveAll(new Predicate<Link>(new Component.LinkFinder(nodeId).Find));
			}
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x000235C4 File Offset: 0x000217C4
		public void OnDestroy()
		{
			this.EndSequence();
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000235CC File Offset: 0x000217CC
		public Link AddLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			if (Utils.ValidateLink(outNode, outName, inNode, inName) == Utils.ValidateLinkResult.Ok)
			{
				return this.AddLink(outNode.id, outName, inNode.id, inName);
			}
			return null;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00023600 File Offset: 0x00021800
		private Link AddLink(int outId, string outName, int inId, string inName)
		{
			if (this.FindLink(outId, outName, inId, inName) != null)
			{
				return null;
			}
			Link link = new Link();
			link.outId = outId;
			link.outName = outName;
			link.inId = inId;
			link.inName = inName;
			this.Links.Add(link);
			return link;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00023650 File Offset: 0x00021850
		public Link FindLink(int outId, string outName, int inId, string inName)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == outId && link.inId == inId && link.outName == outName && link.inName == inName)
				{
					return link;
				}
			}
			return null;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000236F4 File Offset: 0x000218F4
		public void RmvLink(Link link)
		{
			this.Links.Remove(link);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00023704 File Offset: 0x00021904
		private static string GoName(GameObject go)
		{
			return (!(go != null)) ? "null" : go.name;
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00023724 File Offset: 0x00021924
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EB.Sequence.Runtime.Event.Activate(instigator, target, eventType);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00023730 File Offset: 0x00021930
		public void AddToUpdate(Operation node)
		{
			if (!this._activeOperations.Contains(node))
			{
				this._activeOperations.Add(node);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00023750 File Offset: 0x00021950
		public void VariableChanged(Variable variable)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == variable.Id)
				{
					EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
					if (node != null)
					{
						node.OnInputChanged();
					}
				}
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000237DC File Offset: 0x000219DC
		public EB.Sequence.Runtime.Node GetNode(int id)
		{
			EB.Sequence.Runtime.Node node;
			if (this._allNodes.TryGetValue(id, out node))
			{
				return node;
			}
			return null;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00023800 File Offset: 0x00021A00
		protected void Update()
		{
			if (this._activeOperations.Count > 0)
			{
				for (int i = 0; i < this._activeOperations.Count; i++)
				{
					Operation operation = this._activeOperations[i];
					if (!operation.Update())
					{
						this._removeList.Add(operation);
					}
				}
				if (this._removeList.Count > 0)
				{
					foreach (Operation operation2 in this._removeList)
					{
						operation2.IsActive = false;
						this._activeOperations.Remove(operation2);
					}
					this._removeList.Clear();
				}
			}
			if (this._kill)
			{
				this.EndSequence();
				this.DestroyMe();
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00023900 File Offset: 0x00021B00
		protected virtual void DestroyMe()
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00023910 File Offset: 0x00021B10
		public void KillSequence()
		{
			if (!this._kill)
			{
				this._kill = true;
				Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceKilled));
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0002394C File Offset: 0x00021B4C
		protected void AllocateNodes()
		{
			if (this._allNodes.Count > 0)
			{
				return;
			}
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				this._allNodes[node.id] = Utils.CreateRuntimeNode(node, this);
			}
			Component._numNodes += this._allNodes.Count;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000239EC File Offset: 0x00021BEC
		public virtual void StartSequence()
		{
			if (this._dontDestroyOnLoad)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			this.AllocateNodes();
			this.LinkNodes();
			this.ActivateVariables();
			Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceStarted));
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00023A3C File Offset: 0x00021C3C
		protected void ActivateVariables()
		{
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				if (node is Variable)
				{
					this.VariableChanged((Variable)node);
				}
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00023AB8 File Offset: 0x00021CB8
		protected void LinkNodes()
		{
			foreach (Link link in this.Links)
			{
				EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
				EB.Sequence.Runtime.Node node2 = this.GetNode(link.outId);
				if (node == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: inNode is null ", link.inId, " ", base.name }), new object[0]);
				}
				else if (node2 == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: outNode is null ", link.outId, " ", base.name }), new object[0]);
				}
				else
				{
					LinkFieldInfo linkFieldInfo = Utils.ParseField(link.inName);
					LinkFieldInfo linkFieldInfo2 = Utils.ParseField(link.outName);
					if (node2 is Variable && (link.outName == "Value" || link.outName == string.Empty))
					{
						FieldInfo field = node.GetType().GetField(linkFieldInfo.field);
						if (field != null)
						{
							if (field.FieldType.IsArray)
							{
								List<Variable> list = new List<Variable>();
								Variable[] array = (Variable[])field.GetValue(node);
								if (array != null)
								{
									foreach (Variable variable in array)
									{
										list.Add(variable);
									}
								}
								if (linkFieldInfo.index == -1)
								{
									list.Add((Variable)node2);
								}
								else
								{
									while (list.Count <= linkFieldInfo.index)
									{
										list.Add(Variable.Null);
									}
									list[linkFieldInfo.index] = (Variable)node2;
								}
								field.SetValue(node, list.ToArray());
							}
							else
							{
								field.SetValue(node, node2);
							}
						}
						else
						{
							Debug.LogWarning("Failed to find variable link: " + link.inName, new object[0]);
						}
					}
					else
					{
						FieldInfo field2 = node2.GetType().GetField(linkFieldInfo2.field);
						if (field2 != null)
						{
							Trigger trigger2;
							if (field2.FieldType.IsArray)
							{
								List<Trigger> list2 = new List<Trigger>();
								Trigger[] array3 = (Trigger[])field2.GetValue(node2);
								if (array3 != null)
								{
									foreach (Trigger trigger in array3)
									{
										list2.Add(trigger);
									}
								}
								if (linkFieldInfo2.index == -1)
								{
									trigger2 = new Trigger();
									list2.Add(trigger2);
								}
								else
								{
									while (list2.Count <= linkFieldInfo2.index)
									{
										list2.Add(new Trigger());
									}
									trigger2 = list2[linkFieldInfo2.index];
								}
								field2.SetValue(node2, list2.ToArray());
							}
							else
							{
								trigger2 = (Trigger)field2.GetValue(node2);
							}
							MethodInfo method = node.GetType().GetMethod(link.inName);
							if (method != null)
							{
								Delegate @delegate = Delegate.CreateDelegate(typeof(EB.Action), node, method, false);
								if (@delegate != null)
								{
									trigger2.trigger += (EB.Action)@delegate;
								}
								else
								{
									Debug.LogError("Failed to create delegate for function {0} on type {1}", new object[]
									{
										link.inName,
										node.GetType()
									});
								}
							}
							else
							{
								Debug.LogError("Failed to get methodInfo for function {0} on type {1}", new object[]
								{
									link.inName,
									node.GetType()
								});
							}
						}
						else
						{
							Debug.LogWarning("Failed to find link: " + link.outName, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00023EC4 File Offset: 0x000220C4
		public virtual void EndSequence()
		{
			Component._numNodes -= this._allNodes.Count;
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				node.Dispose();
			}
			this._allNodes.Clear();
			this._activeOperations.Clear();
		}

		// Token: 0x04000435 RID: 1077
		[HideInInspector]
		public int NextId = 1;

		// Token: 0x04000436 RID: 1078
		public List<EB.Sequence.Serialization.Node> Nodes = new List<EB.Sequence.Serialization.Node>();

		// Token: 0x04000437 RID: 1079
		public List<Link> Links = new List<Link>();

		// Token: 0x04000438 RID: 1080
		public bool _dontDestroyOnLoad = true;

		// Token: 0x04000439 RID: 1081
		protected List<Operation> _activeOperations = new List<Operation>();

		// Token: 0x0400043A RID: 1082
		protected Dictionary<int, EB.Sequence.Runtime.Node> _allNodes = new Dictionary<int, EB.Sequence.Runtime.Node>();

		// Token: 0x0400043B RID: 1083
		private List<Operation> _removeList = new List<Operation>();

		// Token: 0x0400043C RID: 1084
		private bool _kill;

		// Token: 0x0400043D RID: 1085
		private static int _numNodes;

		// Token: 0x020000DE RID: 222
		private class LinkFinder
		{
			// Token: 0x06000715 RID: 1813 RVA: 0x00023F5C File Offset: 0x0002215C
			public LinkFinder(int id)
			{
				this._id = id;
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x00023F6C File Offset: 0x0002216C
			public bool Find(Link link)
			{
				return link.inId == this._id || link.outId == this._id;
			}

			// Token: 0x0400043E RID: 1086
			private int _id;
		}
	}
}
