using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000395 RID: 917
	[Serializable]
	public static class PackSaveWater
	{
		// Token: 0x02000396 RID: 918
		public class Save : PackSaver<PackSaveWater.V1>
		{
			// Token: 0x06000A8B RID: 2699 RVA: 0x0002E42C File Offset: 0x0002C62C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000397 RID: 919
		public class LoadV1 : PackLoader<PackSaveWater.V1>
		{
			// Token: 0x06000A8D RID: 2701 RVA: 0x0002E43C File Offset: 0x0002C63C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000398 RID: 920
		[AutoUnionIndex(12)]
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A8E RID: 2702 RVA: 0x0002E444 File Offset: 0x0002C644
			public bool Save(EntityManager em, Entity e)
			{
				SWaterLevel swaterLevel;
				if (!em.RequireComponent(e, out swaterLevel))
				{
					return false;
				}
				this.Water = swaterLevel.Water;
				return true;
			}

			// Token: 0x06000A8F RID: 2703 RVA: 0x0002E46C File Offset: 0x0002C66C
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<SWaterLevel>(entity, new SWaterLevel
				{
					Water = this.Water
				});
			}

			// Token: 0x04000963 RID: 2403
			[Key(0)]
			public int Water;
		}
	}
}
