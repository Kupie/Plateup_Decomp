using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000003 RID: 3
	public class CreateExitSelector : ResearchFirstFrameSystem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void OnUpdate()
		{
			this.CreateSelector(false, new Vector3(3f, 0f, -2f));
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002070 File Offset: 0x00000270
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
				ID = AssetReference.ResearchExitText
			});
			base.EntityManager.AddComponentData<CPosition>(entity2, new CPosition(position));
			base.EntityManager.AddComponent<CSelectorEnabled>(entity);
			base.EntityManager.AddComponent<SExitSelector>(entity);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002182 File Offset: 0x00000382
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
