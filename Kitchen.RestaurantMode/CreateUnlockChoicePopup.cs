using System;
using Platforms;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C8 RID: 456
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	[UpdateAfter(typeof(CreateStarIncreasePopup))]
	public class CreateUnlockChoicePopup : NightSystem
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x0001B18C File Offset: 0x0001938C
		protected override void Initialise()
		{
			base.Initialise();
			this.ProgressionOption = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CProgressionOption) }).None(new ComponentType[] { typeof(CProgressionOption.Displayed) }) });
			this.UnlockPopups = base.GetEntityQuery(new ComponentType[] { typeof(CUnlockSelectPopup) });
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001B228 File Offset: 0x00019428
		protected override void OnUpdate()
		{
			if (!this.UnlockPopups.IsEmpty)
			{
				return;
			}
			if (this.ProgressionOption.IsEmpty)
			{
				return;
			}
			if (PlatformSettings.IsDemoMode && this._SingletonEntityQuery_SDay_48.GetSingleton<SDay>().Day >= 6)
			{
				return;
			}
			NativeArray<CProgressionOption> nativeArray = this.ProgressionOption.ToComponentDataArray<CProgressionOption>(Allocator.Temp);
			NativeArray<Entity> nativeArray2 = this.ProgressionOption.ToEntityArray(Allocator.Temp);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPopup),
				typeof(CHideView),
				typeof(CUnlockSelectPopup),
				typeof(CRequiresView),
				typeof(CCaptureInput)
			});
			base.EntityManager.SetComponentData<CPopup>(entity, new CPopup
			{
				Priority = PopupPriority.UnlockChoice
			});
			base.EntityManager.SetComponentData<CCaptureInput>(entity, new CCaptureInput
			{
				AllUsers = true
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				ViewMode = ViewMode.Screen,
				Type = ViewType.UnlockSelectionPopup
			});
			DynamicBuffer<CUnlockSelectPopupOption> dynamicBuffer = base.EntityManager.AddBuffer<CUnlockSelectPopupOption>(entity);
			UnlockRewardType unlockRewardType = UnlockRewardType.Standard;
			for (int i = 0; i < nativeArray.Length; i++)
			{
				CProgressionOption cprogressionOption = nativeArray[i];
				dynamicBuffer.Add(new CUnlockSelectPopupOption
				{
					ID = cprogressionOption.ID,
					Entity = nativeArray2[i]
				});
				CUnlockSelectPopupType cunlockSelectPopupType;
				if (base.Require<CUnlockSelectPopupType>(nativeArray2[i], out cunlockSelectPopupType))
				{
					unlockRewardType = cunlockSelectPopupType.RewardType;
				}
			}
			base.Set<CUnlockSelectPopupType>(entity, new CUnlockSelectPopupType
			{
				RewardType = unlockRewardType
			});
			base.EntityManager.AddComponent<CProgressionOption.Displayed>(this.ProgressionOption);
			nativeArray.Dispose();
			nativeArray2.Dispose();
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001B534 File Offset: 0x00019734
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SDay_48 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x04000452 RID: 1106
		private EntityQuery ProgressionOption;

		// Token: 0x04000453 RID: 1107
		private EntityQuery UnlockPopups;

		// Token: 0x04000454 RID: 1108
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_48;
	}
}
