using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000DD RID: 221
	public class CreateVersionOverlay : GenericSystemBase
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00009F1C File Offset: 0x0000811C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<CreateVersionOverlay.SVersionOverlay>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CreateVersionOverlay.SVersionOverlay>(entity, default(CreateVersionOverlay.SVersionOverlay));
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(new Vector3(1f, 0f, 0f)));
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				ViewMode = ViewMode.Screen,
				Type = ViewType.VersionOverlay
			});
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x020000DE RID: 222
		private struct SVersionOverlay : IComponentData
		{
		}
	}
}
