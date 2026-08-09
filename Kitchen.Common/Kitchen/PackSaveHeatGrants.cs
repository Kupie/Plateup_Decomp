using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200037D RID: 893
	public static class PackSaveHeatGrants
	{
		// Token: 0x0200037E RID: 894
		public class Save : PackSaver<PackSaveHeatGrants.V1>
		{
			// Token: 0x06000A64 RID: 2660 RVA: 0x0002DDBB File Offset: 0x0002BFBB
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200037F RID: 895
		public class LoadV1 : PackLoader<PackSaveHeatGrants.V1>
		{
			// Token: 0x06000A66 RID: 2662 RVA: 0x0002DDCB File Offset: 0x0002BFCB
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000380 RID: 896
		[MessagePackObject(false)]
		[AutoUnionIndex(14)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A67 RID: 2663 RVA: 0x0002DDD4 File Offset: 0x0002BFD4
			public bool Save(EntityManager em, Entity e)
			{
				CHeatGrant cheatGrant;
				if (!em.RequireComponent(e, out cheatGrant))
				{
					return false;
				}
				this.Dish = cheatGrant.Dish;
				this.Level = cheatGrant.HeatLevel;
				return true;
			}

			// Token: 0x06000A68 RID: 2664 RVA: 0x0002DE08 File Offset: 0x0002C008
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<CHeatGrant>(entity, new CHeatGrant
				{
					Dish = this.Dish,
					HeatLevel = this.Level
				});
			}

			// Token: 0x0400094B RID: 2379
			[Key(0)]
			public int Dish;

			// Token: 0x0400094C RID: 2380
			[Key(1)]
			public int Level;
		}
	}
}
