using System;
using System.Collections.Generic;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000002 RID: 2
	[Node.CreateNodeMenuAttribute("Menu Item")]
	[Node.NodeWidthAttribute(300)]
	public class AddMenuItem : ReferenceNode<Item>, IUnlockNode
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public override object GetValue(NodePort port)
		{
			return null;
		}

		// Token: 0x04000001 RID: 1
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public UnlockConnection UnlockedBy;

		// Token: 0x04000002 RID: 2
		public MenuPhase Phase = MenuPhase.Main;

		// Token: 0x04000003 RID: 3
		public float Weight = 1f;

		// Token: 0x04000004 RID: 4
		public DynamicMenuType DynamicMenuType;

		// Token: 0x04000005 RID: 5
		public Item DynamicMenuIngredient;

		// Token: 0x04000006 RID: 6
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false, dynamicPortList = true)]
		public List<Item> IngredientUnlocks;
	}
}
