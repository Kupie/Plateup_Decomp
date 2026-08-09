using System;
using KitchenData;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000109 RID: 265
	public class StartPracticePopup : GenericChoicePopupManager
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000F60B File Offset: 0x0000D80B
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.EnterPracticeMode;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000F610 File Offset: 0x0000D810
		public override Entity CreateNewPopup(Entity request)
		{
			base.World.Add(new CRequestSave
			{
				SaveType = SaveType.AutoFull
			});
			return base.PopupUtilities.CreateGenericPopup<StartPracticePopup.CRequest>(GenericChoiceType.AcceptOrCancel, PopupType.EnterPracticeMode, PopupLocation.Centre);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000F64C File Offset: 0x0000D84C
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			if (decision == GenericChoiceDecision.Accept)
			{
				base.Set<SPracticeMode>();
				base.Set<StartNewDay.STriggerStartDay>();
			}
			return true;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000F664 File Offset: 0x0000D864
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(StartPracticePopup.CRequest) }));
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000F584 File Offset: 0x0000D784
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0200010A RID: 266
		[MessagePackObject(false)]
		public struct CRequest : IManagedPopupData, IComponentData
		{
		}
	}
}
