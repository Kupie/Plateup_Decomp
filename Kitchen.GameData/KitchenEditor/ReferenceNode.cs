using System;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x0200000C RID: 12
	public abstract class ReferenceNode<T> : Node, IGameDataReference where T : GameDataObject
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000021F1 File Offset: 0x000003F1
		public GameDataObject RefersTo
		{
			get
			{
				return this.Item;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000021FE File Offset: 0x000003FE
		private void OnValidate()
		{
			base.name = ((this.Item == null) ? "Reference" : this.Item.name);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002230 File Offset: 0x00000430
		public override object GetValue(NodePort port)
		{
			return this.Item;
		}

		// Token: 0x04000014 RID: 20
		[Node.OutputAttribute(Node.ShowBackingValue.Always, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public T Item;
	}
}
