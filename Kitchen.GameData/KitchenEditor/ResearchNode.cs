using System;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x0200000D RID: 13
	[Node.CreateNodeMenuAttribute("Research Upgrade")]
	public class ResearchNode : Node, IResearchNode
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002245 File Offset: 0x00000445
		public GameDataObject RefersTo
		{
			get
			{
				return this.Item;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000224D File Offset: 0x0000044D
		private void OnValidate()
		{
			base.name = ((this.Item == null) ? "Empty Research" : this.RefersTo.name);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002275 File Offset: 0x00000475
		public override object GetValue(NodePort port)
		{
			return this.Item;
		}

		// Token: 0x04000015 RID: 21
		[Node.OutputAttribute(Node.ShowBackingValue.Always, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public Research Item;

		// Token: 0x04000016 RID: 22
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection Requires;

		// Token: 0x04000017 RID: 23
		[Node.OutputAttribute(Node.ShowBackingValue.Never, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection LeadsTo;
	}
}
