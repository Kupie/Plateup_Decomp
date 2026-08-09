using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000122 RID: 290
	public class CreateStartDayWarning : NightSystem
	{
		// Token: 0x060003DD RID: 989 RVA: 0x00011D04 File Offset: 0x0000FF04
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SStartDayWarnings>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(SStartDayWarnings),
				typeof(CCaptureInput),
				typeof(CCapturePassthrough),
				typeof(CPlayersReadyToStart)
			});
			base.EntityManager.AddComponentData<CCaptureInput>(entity, new CCaptureInput
			{
				AllUsers = true
			});
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.StartDayMessage,
				ViewMode = ViewMode.Screen
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0.95f, 0f)));
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00011E28 File Offset: 0x00010028
		public override void BeforeSaving(SaveSystemType system_type)
		{
			Entity entity;
			if (base.RequireEntity<SStartDayWarnings>(out entity))
			{
				base.EntityManager.DestroyEntity(entity);
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
