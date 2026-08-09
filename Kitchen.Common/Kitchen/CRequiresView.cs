using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000590 RID: 1424
	public struct CRequiresView : IComponentData
	{
		// Token: 0x06001119 RID: 4377 RVA: 0x000479CC File Offset: 0x00045BCC
		public static implicit operator ViewType(CRequiresView a)
		{
			return a.Type;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x000479D4 File Offset: 0x00045BD4
		public static implicit operator CRequiresView(ViewType a)
		{
			return new CRequiresView
			{
				Type = a
			};
		}

		// Token: 0x04000E61 RID: 3681
		public ViewType Type;

		// Token: 0x04000E62 RID: 3682
		public bool PhysicsDriven;

		// Token: 0x04000E63 RID: 3683
		public ViewMode ViewMode;
	}
}
