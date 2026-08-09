using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200033F RID: 831
	public class TransitionUtilities : Utility
	{
		// Token: 0x060009D2 RID: 2514 RVA: 0x0002BB24 File Offset: 0x00029D24
		public Entity StartTransition(SceneType next_scene_type)
		{
			if (base.HasSingleton<SPerformSceneTransition>())
			{
				return default(Entity);
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SPerformSceneTransition),
				typeof(CDoNotPersist)
			});
			base.EntityManager.SetComponentData<SPerformSceneTransition>(entity, new SPerformSceneTransition
			{
				NextScene = next_scene_type
			});
			return entity;
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00017749 File Offset: 0x00015949
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
