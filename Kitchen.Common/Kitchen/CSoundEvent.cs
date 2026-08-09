using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000476 RID: 1142
	public struct CSoundEvent : IComponentData
	{
		// Token: 0x06000C9D RID: 3229 RVA: 0x00039578 File Offset: 0x00037778
		public static Entity Create(EntityCommandBuffer ecb, SoundEvent e)
		{
			Entity entity = ecb.CreateEntity();
			ecb.AddComponent<CSoundEvent>(entity, new CSoundEvent
			{
				Event = e
			});
			ecb.AddComponent<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.SoundEvent
			});
			ecb.AddComponent<CPosition>(entity, default(CPosition));
			return entity;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000395D4 File Offset: 0x000377D4
		public static Entity Create(EntityManager em, SoundEvent e)
		{
			Entity entity = em.CreateEntity();
			em.AddComponentData<CSoundEvent>(entity, new CSoundEvent
			{
				Event = e
			});
			em.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.SoundEvent
			});
			em.AddComponentData<CPosition>(entity, default(CPosition));
			return entity;
		}

		// Token: 0x04000BDF RID: 3039
		public SoundEvent Event;
	}
}
