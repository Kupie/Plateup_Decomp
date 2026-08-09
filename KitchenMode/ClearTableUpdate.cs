using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200049C RID: 1180
	[UpdateInGroup(typeof(TableUpdatesGroup), OrderLast = true)]
	public class ClearTableUpdate : TableUpdateSystem
	{
		// Token: 0x06000D32 RID: 3378 RVA: 0x00038FB8 File Offset: 0x000371B8
		protected override void OnUpdate()
		{
			Entity singletonEntity = this._SingletonEntityQuery_SPerformTableUpdate_10.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00038FF1 File Offset: 0x000371F1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPerformTableUpdate_10 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformTableUpdate>() });
		}

		// Token: 0x04000CAA RID: 3242
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_10;
	}
}
