using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200018C RID: 396
	public class ActivateFullSavePopup : GenericChoicePopupManager
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000031ED File Offset: 0x000013ED
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.LoadPreviousSave;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00015B18 File Offset: 0x00013D18
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, this.ManagedType, PopupLocation.Centre);
			base.CopyData<CLocationPopupRequest>(request, entity);
			return entity;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00015B48 File Offset: 0x00013D48
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			CLocationPopupRequest clocationPopupRequest;
			if (!base.Require<CLocationPopupRequest>(popup, out clocationPopupRequest))
			{
				return true;
			}
			if (decision != GenericChoiceDecision.Accept)
			{
				return true;
			}
			base.Set<SSelectedLocation>(new SSelectedLocation
			{
				Valid = true,
				Selected = clocationPopupRequest.Location
			});
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SPerformSceneTransition),
				typeof(CDoNotPersist)
			});
			base.EntityManager.SetComponentData<SPerformSceneTransition>(entity, new SPerformSceneTransition
			{
				NextScene = SceneType.LoadFullAutosave
			});
			return true;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00015B0F File Offset: 0x00013D0F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
