using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000002 RID: 2
	public class ActivateTutorialMode : InteractionSystem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.HasComponent<CTriggerTutorial>(data.Target);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205E File Offset: 0x0000025E
		protected override void Perform(ref InteractionData data)
		{
			this.ShouldPerformLoad = true;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002068 File Offset: 0x00000268
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			this.ShouldPerformLoad = false;
			if (base.HasSingleton<ActivateTutorialMode.STutorialModePopup>())
			{
				Entity singletonEntity = this._SingletonEntityQuery_STutorialModePopup_0.GetSingletonEntity();
				GenericChoiceDecision decision = base.GetComponent<CGenericChoicePopup>(singletonEntity).Decision;
				if (decision != GenericChoiceDecision.Accept)
				{
					if (decision == GenericChoiceDecision.Cancel)
					{
						base.SetComponent<CPopup>(singletonEntity, new CPopup
						{
							Dismiss = true
						});
					}
				}
				else
				{
					base.SetComponent<CPopup>(singletonEntity, new CPopup
					{
						Dismiss = true
					});
					Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
					{
						typeof(SPerformSceneTransition),
						typeof(CDoNotPersist)
					});
					base.EntityManager.SetComponentData<SPerformSceneTransition>(entity, new SPerformSceneTransition
					{
						NextScene = SceneType.Tutorial
					});
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021D4 File Offset: 0x000003D4
		protected override void AfterRun()
		{
			base.AfterRun();
			if (this.ShouldPerformLoad)
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(CPopup),
					typeof(CGenericChoicePopup),
					typeof(CPosition),
					typeof(CRequiresView),
					typeof(CCaptureInput),
					typeof(ActivateTutorialMode.STutorialModePopup)
				});
				base.EntityManager.SetComponentData<CPopup>(entity, new CPopup
				{
					Priority = PopupPriority.LoadSave
				});
				base.EntityManager.SetComponentData<CGenericChoicePopup>(entity, new CGenericChoicePopup
				{
					Type = GenericChoiceType.AcceptOrCancel,
					TextSet = PopupType.StartTutorial
				});
				base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0.5f, 0f)));
				base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
				{
					ViewMode = ViewMode.Screen,
					Type = ViewType.GenericChoicePopup
				});
				base.EntityManager.SetComponentData<CCaptureInput>(entity, new CCaptureInput
				{
					AllUsers = true
				});
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002352 File Offset: 0x00000552
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STutorialModePopup_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<ActivateTutorialMode.STutorialModePopup>() });
		}

		// Token: 0x04000001 RID: 1
		private bool ShouldPerformLoad;

		// Token: 0x04000002 RID: 2
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STutorialModePopup_0;

		// Token: 0x02000003 RID: 3
		private struct STutorialModePopup : IComponentData
		{
		}
	}
}
