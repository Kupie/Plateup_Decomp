using System;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x0200000A RID: 10
	[Node.CreateNodeMenuAttribute("Item")]
	public class ItemReferenceNode : ReferenceNode<Item>, IProcessResultNode, IGameDataReference, IProcessNode
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000021E1 File Offset: 0x000003E1
		ProcessConnection IProcessResultNode.SourceProcesses
		{
			get
			{
				return this.SourceProcesses;
			}
		}

		// Token: 0x04000013 RID: 19
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public ProcessConnection SourceProcesses;
	}
}
