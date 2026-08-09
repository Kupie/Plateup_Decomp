using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200006C RID: 108
	public class FullSaveAtNight : NightSystem
	{
		// Token: 0x0600015E RID: 350 RVA: 0x00007E50 File Offset: 0x00006050
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsNightFirstUpdate>() && base.HasSingleton<FullSaveAtNight.SHasSaved>())
			{
				base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SHasSaved_16.GetSingletonEntity());
				return;
			}
			if (base.HasSingleton<FullSaveAtNight.SHasSaved>())
			{
				return;
			}
			if (base.Time.IsPaused)
			{
				return;
			}
			Debug.LogWarning("Performing a full save");
			base.World.Add<FullSaveAtNight.SHasSaved>();
			base.World.Add(new CRequestSave
			{
				SaveType = SaveType.AutoFull
			});
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00007F05 File Offset: 0x00006105
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SHasSaved_16 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<FullSaveAtNight.SHasSaved>() });
		}

		// Token: 0x040000F3 RID: 243
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SHasSaved_16;

		// Token: 0x0200006D RID: 109
		private struct SHasSaved : IComponentData
		{
		}
	}
}
