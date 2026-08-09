using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000375 RID: 885
	[Serializable]
	public static class PackSaveCompost
	{
		// Token: 0x02000376 RID: 886
		public class Save : PackSaver<PackSaveCompost.V1>
		{
			// Token: 0x06000A58 RID: 2648 RVA: 0x0002DC7C File Offset: 0x0002BE7C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000377 RID: 887
		public class LoadV1 : PackLoader<PackSaveCompost.V1>
		{
			// Token: 0x06000A5A RID: 2650 RVA: 0x0002DC8C File Offset: 0x0002BE8C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
			}
		}

		// Token: 0x02000378 RID: 888
		[MessagePackObject(false)]
		[AutoUnionIndex(13)]
		[Serializable]
		public struct V1 : IPackSaveObject, ISaveObject
		{
			// Token: 0x06000A5B RID: 2651 RVA: 0x0002DC94 File Offset: 0x0002BE94
			public bool Save(EntityManager em, Entity e)
			{
				SCompostLevel scompostLevel;
				if (!em.RequireComponent(e, out scompostLevel))
				{
					return false;
				}
				this.Compost = scompostLevel.Compost;
				return true;
			}

			// Token: 0x06000A5C RID: 2652 RVA: 0x0002DCBC File Offset: 0x0002BEBC
			public void Load(EntityManager em)
			{
				Entity entity = em.CreateEntity();
				em.AddComponent<CPersistThroughSceneChanges>(entity);
				em.AddComponentData<SCompostLevel>(entity, new SCompostLevel
				{
					Compost = this.Compost
				});
			}

			// Token: 0x04000947 RID: 2375
			[Key(0)]
			public int Compost;
		}
	}
}
