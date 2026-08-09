using System;
using KitchenData;
using XNode;

namespace KitchenEditor.Reference
{
	// Token: 0x02000016 RID: 22
	[Node.CreateNodeMenuAttribute("Unlock")]
	public class UnlockReferenceNode : ReferenceNode<Unlock>, IUnlockNode
	{
		// Token: 0x0400001A RID: 26
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection Prerequisites;

		// Token: 0x0400001B RID: 27
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection Blockers;

		// Token: 0x0400001C RID: 28
		[Node.OutputAttribute(Node.ShowBackingValue.Never, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection Unlocks;
	}
}
