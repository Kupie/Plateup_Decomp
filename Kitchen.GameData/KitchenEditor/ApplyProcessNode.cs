using System;
using KitchenData;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000007 RID: 7
	[Node.NodeTintAttribute("#8A5164")]
	[Node.CreateNodeMenuAttribute("Apply Process")]
	public class ApplyProcessNode : Node, IProcessNode
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002070 File Offset: 0x00000270
		private void OnValidate()
		{
			if (this.Process == null)
			{
				base.name = "Apply Process";
				return;
			}
			try
			{
				base.name = string.Format("{0} ({1}s)", this.Process.name, this.Duration);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020D4 File Offset: 0x000002D4
		public override object GetValue(NodePort port)
		{
			return null;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020D8 File Offset: 0x000002D8
		public Item.ItemProcess Build(IGameDataObjectMap map)
		{
			IGameDataReference gameDataReference = base.GetOutputPort("Result").GetConnection(0).node as IGameDataReference;
			if (gameDataReference != null)
			{
				return new Item.ItemProcess
				{
					Duration = this.Duration,
					IsBad = this.IsBad,
					Process = this.Process,
					Result = map.Get<Item>((Item)gameDataReference.RefersTo)
				};
			}
			throw new Exception("Process not linked to Item");
		}

		// Token: 0x04000007 RID: 7
		[Node.InputAttribute(Node.ShowBackingValue.Unconnected, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public Item Input;

		// Token: 0x04000008 RID: 8
		[Node.OutputAttribute(Node.ShowBackingValue.Never, Node.ConnectionType.Multiple, Node.TypeConstraint.None, false)]
		public ProcessConnection Result;

		// Token: 0x04000009 RID: 9
		public Process Process;

		// Token: 0x0400000A RID: 10
		public float Duration;

		// Token: 0x0400000B RID: 11
		public bool IsBad;
	}
}
