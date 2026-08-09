using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000035 RID: 53
	public class CreateSelectors : FranchiseBuilderFirstFrameSystem
	{
		// Token: 0x060000A3 RID: 163 RVA: 0x00004FE3 File Offset: 0x000031E3
		protected override void OnUpdate()
		{
			this.CreateSelector(false, new Vector3(3f, 0f, -2f));
			this.CreateSelector(true, new Vector3(-3f, 0f, -2f));
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000501C File Offset: 0x0000321C
		private void CreateSelector(bool is_claim, Vector3 position)
		{
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CGroupSelector>(entity, new CGroupSelector
			{
				Bounds = new Bounds(position, new Vector3(4f, 10f, 3f))
			});
			base.EntityManager.AddComponentData<CMaintainInView>(entity, new CMaintainInView
			{
				Radius = 4f
			});
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.GroupSelector
			});
			Entity entity2 = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CCreateAppliance>(entity2, new CCreateAppliance
			{
				ID = AssetReference.FranchiseBuilderText
			});
			base.EntityManager.AddComponentData<CPosition>(entity2, new CPosition(position));
			if (is_claim)
			{
				base.EntityManager.AddComponent<CSelectorEnabled>(entity);
				base.EntityManager.AddComponentData<SClaimExpSelector>(entity2, new SClaimExpSelector
				{
					Selector = entity
				});
				return;
			}
			base.EntityManager.AddComponentData<SCreateFranchiseSelector>(entity2, new SCreateFranchiseSelector
			{
				Selector = entity
			});
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0000515E File Offset: 0x0000335E
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
