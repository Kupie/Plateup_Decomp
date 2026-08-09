using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200003A RID: 58
	[Node.NodeWidthAttribute(300)]
	public abstract class Module : Node
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x00005B30 File Offset: 0x00003D30
		protected bool TryGetInput<T>(string portName, out T result)
		{
			NodePort inputPort = base.GetInputPort(portName);
			if (inputPort != null && inputPort.IsConnected && inputPort.Connection != null)
			{
				object inputValue = inputPort.GetInputValue();
				if (inputValue is T)
				{
					T t = (T)((object)inputValue);
					result = t;
					return true;
				}
			}
			result = default(T);
			return false;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005B80 File Offset: 0x00003D80
		protected bool TryGetInput<T>(string portName, out List<T> result)
		{
			NodePort inputPort = base.GetInputPort(portName);
			if (inputPort != null && inputPort.IsConnected && inputPort.Connection != null)
			{
				using (List<NodePort>.Enumerator enumerator = inputPort.GetConnections().GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						NodePort nodePort = enumerator.Current;
						object[] inputValues = inputPort.GetInputValues();
						result = inputValues.FilterCast<T>().ToList<T>();
						return true;
					}
				}
			}
			result = new List<T>();
			return false;
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005C0C File Offset: 0x00003E0C
		public IEnumerable<Module> Parents
		{
			get
			{
				return base.Ports.Where(delegate(NodePort p)
				{
					if (p.IsInput && p.IsConnected)
					{
						NodePort connection = p.Connection;
						return ((connection != null) ? connection.node : null) is Module;
					}
					return false;
				}).Select(delegate(NodePort p)
				{
					NodePort connection2 = p.Connection;
					return ((connection2 != null) ? connection2.node : null) as Module;
				});
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005C68 File Offset: 0x00003E68
		public void UpdateAll()
		{
			LayoutGraph layoutGraph = this.graph as LayoutGraph;
			if (layoutGraph != null)
			{
				layoutGraph.Update();
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005C8A File Offset: 0x00003E8A
		public virtual void UpdateDisplay()
		{
			this.Update();
			this.UpdateChildren();
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005C98 File Offset: 0x00003E98
		public virtual void Update()
		{
			this.PerformUpdate();
			this.GenerateTexture();
		}

		// Token: 0x060000CB RID: 203
		protected abstract void PerformUpdate();

		// Token: 0x060000CC RID: 204 RVA: 0x00005CA8 File Offset: 0x00003EA8
		private void UpdateChildren()
		{
			foreach (NodePort nodePort in base.Ports.Where((NodePort p) => !p.IsInput))
			{
				foreach (NodePort nodePort2 in nodePort.GetConnections())
				{
					Module module = nodePort2.node as Module;
					if (module != null)
					{
						module.Update();
					}
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005D60 File Offset: 0x00003F60
		public override void OnCreateConnection(NodePort from, NodePort to)
		{
			this.Update();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005D68 File Offset: 0x00003F68
		public override void OnRemoveConnection(NodePort port)
		{
			this.Update();
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005D70 File Offset: 0x00003F70
		public virtual Texture2D GenerateTexture()
		{
			return null;
		}

		// Token: 0x04000082 RID: 130
		[HideInInspector]
		public Texture2D Texture;
	}
}
