using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000379 RID: 889
	public static class PackSaveExpGrants
	{
		// Token: 0x0200037A RID: 890
		public class Save : PackSaver<PackSaveExpGrants.V1>
		{
			// Token: 0x06000A5E RID: 2654 RVA: 0x0002DD01 File Offset: 0x0002BF01
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200037B RID: 891
		public class LoadV1 : PackLoader<PackSaveExpGrants.V1>
		{
			// Token: 0x06000A60 RID: 2656 RVA: 0x0002DD11 File Offset: 0x0002BF11
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x0200037C RID: 892
		[AutoUnionIndex(0)]
		[MessagePackObject(false)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A61 RID: 2657 RVA: 0x0002DD1C File Offset: 0x0002BF1C
			public bool Save(EntityManager em, Entity e)
			{
				CExpGrant cexpGrant;
				if (!em.RequireComponent(e, out cexpGrant))
				{
					return false;
				}
				this.Amount = cexpGrant.Amount;
				this.ExpIdentifier = cexpGrant.ExpIdentifier;
				this.IsGranted = cexpGrant.IsGranted;
				return true;
			}

			// Token: 0x06000A62 RID: 2658 RVA: 0x0002DD5C File Offset: 0x0002BF5C
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<CExpGrant>(entity, new CExpGrant
				{
					Amount = this.Amount,
					ExpIdentifier = this.ExpIdentifier,
					IsGranted = this.IsGranted
				});
			}

			// Token: 0x04000948 RID: 2376
			[Key(0)]
			public int Amount;

			// Token: 0x04000949 RID: 2377
			[Key(1)]
			public int ExpIdentifier;

			// Token: 0x0400094A RID: 2378
			[Key(2)]
			public bool IsGranted;
		}
	}
}
