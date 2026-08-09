using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000107 RID: 263
	public class RecipePopup : GenericChoicePopupManager
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0000F5A3 File Offset: 0x0000D7A3
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.Recipe;
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			return true;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000F5A8 File Offset: 0x0000D7A8
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreateGenericPopup(GenericChoiceType.OnlyAccept, this.ManagedType, PopupLocation.Centre);
			base.CopyData<CPopupRecipe>(request, entity);
			return entity;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000F584 File Offset: 0x0000D784
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
