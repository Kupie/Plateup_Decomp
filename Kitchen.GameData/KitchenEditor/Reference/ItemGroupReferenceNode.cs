using System;
using KitchenData;
using XNode;

namespace KitchenEditor.Reference
{
	// Token: 0x02000015 RID: 21
	[Node.CreateNodeMenuAttribute("Item Group")]
	public class ItemGroupReferenceNode : ReferenceNode<ItemGroup>, IProcessResultNode, IGameDataReference, IProcessNode
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002968 File Offset: 0x00000B68
		ProcessConnection IProcessResultNode.SourceProcesses
		{
			get
			{
				return this.SourceProcesses;
			}
		}

		// Token: 0x04000018 RID: 24
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public ProcessConnection SourceProcesses;

		// Token: 0x04000019 RID: 25
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public ProcessSetConnection Sets;
	}
}
