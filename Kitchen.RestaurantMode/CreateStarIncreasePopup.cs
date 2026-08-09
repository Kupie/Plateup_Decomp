using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001C4 RID: 452
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	[UpdateAfter(typeof(FindBonusUnlocks))]
	public class CreateStarIncreasePopup : StartOfNightSystem
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x0001ADD8 File Offset: 0x00018FD8
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SIsRestartedDay>())
			{
				return;
			}
			int day = this._SingletonEntityQuery_SDay_47.GetSingleton<SDay>().Day;
			if (day % 3 != 0 || day >= ProgressionHelpers.FinalDay)
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPopup),
				typeof(CHideView),
				typeof(CStarIncreasePopup),
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(CCaptureInput)
			});
			base.EntityManager.SetComponentData<CPopup>(entity, new CPopup
			{
				Priority = PopupPriority.StarIncrease
			});
			base.EntityManager.SetComponentData<CStarIncreasePopup>(entity, new CStarIncreasePopup
			{
				StarCount = Mathf.FloorToInt((float)(day / 3))
			});
			base.EntityManager.SetComponentData<CCaptureInput>(entity, new CCaptureInput
			{
				AllUsers = true
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.StarUnlockPopup,
				ViewMode = ViewMode.Screen
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0.5f, 0f)));
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001B00D File Offset: 0x0001920D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_47 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x0400044C RID: 1100
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_47;
	}
}
