using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen.Conversions
{
	// Token: 0x02000715 RID: 1813
	public class ConvertStatus : GameSystemBase
	{
		// Token: 0x0600149B RID: 5275 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void OnUpdate()
		{
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000571E8 File Offset: 0x000553E8
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			SGlobalStatus sglobalStatus;
			Entity entity;
			if (!base.Require<SGlobalStatus>(out sglobalStatus) || !base.RequireEntity<SGlobalStatus>(out entity))
			{
				return;
			}
			Debug.LogWarning("Detected old status save, converting to new format");
			base.Set<SGlobalStatusList>(new SGlobalStatusList(sglobalStatus));
			base.EntityManager.DestroyEntity(entity);
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
