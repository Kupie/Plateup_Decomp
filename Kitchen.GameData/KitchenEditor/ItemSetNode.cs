using System;
using System.Linq;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000008 RID: 8
	[Node.NodeTintAttribute("#3E5D5B")]
	[Node.CreateNodeMenuAttribute("Combine With")]
	public class ItemSetNode : Node, IProcessNode
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000215F File Offset: 0x0000035F
		public override object GetValue(NodePort port)
		{
			return null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002164 File Offset: 0x00000364
		public ItemGroup.ItemSet Build(IGameDataObjectMap map)
		{
			Item[] inputValues = base.GetInputValues<Item>("Items", Array.Empty<Item>());
			return new ItemGroup.ItemSet
			{
				Min = this.Min,
				Max = this.Max,
				IsMandatory = this.IsMandatory,
				RequiresUnlock = this.RequiresUnlock,
				OrderingOnly = this.IsOrderOnly,
				Items = inputValues.ToList<Item>()
			};
		}

		// Token: 0x0400000C RID: 12
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public Item Items;

		// Token: 0x0400000D RID: 13
		[Node.OutputAttribute(Node.ShowBackingValue.Never, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public ProcessSetConnection Result;

		// Token: 0x0400000E RID: 14
		public int Min;

		// Token: 0x0400000F RID: 15
		public int Max;

		// Token: 0x04000010 RID: 16
		public bool IsMandatory;

		// Token: 0x04000011 RID: 17
		public bool RequiresUnlock;

		// Token: 0x04000012 RID: 18
		public bool IsOrderOnly;
	}
}
