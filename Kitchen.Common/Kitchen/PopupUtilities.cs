using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001BC RID: 444
	public class PopupUtilities : Utility
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x000174A4 File Offset: 0x000156A4
		public Entity RequestManagedPopup(PopupType type)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(ManagePopups.CPopupRequest) });
			base.EntityManager.SetComponentData<ManagePopups.CPopupRequest>(entity, new ManagePopups.CPopupRequest
			{
				PopupType = type
			});
			return entity;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00017500 File Offset: 0x00015700
		public Entity RequestManagedPopup<T>(PopupType type, T data) where T : struct, IManagedPopupData
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(ManagePopups.CPopupRequest) });
			base.EntityManager.SetComponentData<ManagePopups.CPopupRequest>(entity, new ManagePopups.CPopupRequest
			{
				PopupType = type
			});
			base.EntityManager.AddComponentData<T>(entity, data);
			return entity;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001756C File Offset: 0x0001576C
		public Entity CreateGenericPopup(GenericChoiceType choice_type, PopupType popup_type, Vector2 location)
		{
			Entity entity = this.CreatePopup(ViewType.GenericChoicePopup, location, popup_type);
			base.EntityManager.AddComponentData<CGenericChoicePopup>(entity, new CGenericChoicePopup
			{
				Type = choice_type,
				TextSet = popup_type
			});
			return entity;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000175B0 File Offset: 0x000157B0
		public Entity CreateGenericPopup<T>(GenericChoiceType choice_type, PopupType popup_type, Vector2 location) where T : struct, IComponentData
		{
			Entity entity = this.CreateGenericPopup(choice_type, popup_type, location);
			base.EntityManager.AddComponent<T>(entity);
			return entity;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000175D8 File Offset: 0x000157D8
		public Entity CreatePopup(ViewType view_type, Vector2 location, PopupType type)
		{
			int num = PopupPriority.Get(type);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPopup),
				typeof(ManagePopups.CManagedPopup),
				typeof(CHideView),
				typeof(CPosition),
				typeof(CGamePauseRequest),
				typeof(CRequiresView),
				typeof(CCaptureInput)
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(location));
			base.EntityManager.SetComponentData<ManagePopups.CManagedPopup>(entity, new ManagePopups.CManagedPopup
			{
				PopupType = type
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				ViewMode = ViewMode.Screen,
				Type = view_type
			});
			base.EntityManager.SetComponentData<CPopup>(entity, new CPopup
			{
				Priority = num
			});
			base.EntityManager.SetComponentData<CCaptureInput>(entity, new CCaptureInput
			{
				AllUsers = true
			});
			return entity;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00017749 File Offset: 0x00015949
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
