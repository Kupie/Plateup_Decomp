using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001FB RID: 507
	public class CreateRerollTrigger : NightSystem
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<CreateRerollTrigger.SRerollTrigger>())
			{
				return;
			}
			if (base.GetOrDefault<SDay>().Day <= 0)
			{
				return;
			}
			Vector3 rerollTile = base.GetRerollTile();
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CreateRerollTrigger.SRerollTrigger)
			});
			base.EntityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.ShopRerollTrigger
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(rerollTile));
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x020001FC RID: 508
		private struct SRerollTrigger : IComponentData
		{
		}
	}
}
