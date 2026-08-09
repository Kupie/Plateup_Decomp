using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001C3 RID: 451
	[UpdateAfter(typeof(CreateStarIncreasePopup))]
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	public class CreateFranchiseCreatedPopup : StartOfNightSystem
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x0001AB7C File Offset: 0x00018D7C
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsRestartedDay>())
			{
				return;
			}
			if (this._SingletonEntityQuery_SDay_46.GetSingleton<SDay>().Day != ProgressionHelpers.FinalDay)
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPopup),
				typeof(CHideView),
				typeof(CFranchiseCreatedPopup),
				typeof(CStarIncreasePopup),
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(CCaptureInput)
			});
			base.EntityManager.SetComponentData<CPopup>(entity, new CPopup
			{
				Priority = PopupPriority.FranchiseCreated
			});
			base.EntityManager.SetComponentData<CCaptureInput>(entity, new CCaptureInput
			{
				AllUsers = true
			});
			base.EntityManager.SetComponentData<CStarIncreasePopup>(entity, new CStarIncreasePopup
			{
				StarCount = 5
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.FranchiseCreatedPopup,
				ViewMode = ViewMode.Screen
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0.5f, 0f)));
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001ADA9 File Offset: 0x00018FA9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_46 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x0400044B RID: 1099
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_46;
	}
}
