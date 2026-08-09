using System;
using Unity.Entities;

namespace KitchenData
{
	// Token: 0x02000051 RID: 81
	public interface IAttachmentLogic : IAttachableProperty, IComponentData
	{
		// Token: 0x060000C1 RID: 193
		void Attach(EntityManager em, EntityCommandBuffer ecb, Entity e);
	}
}
