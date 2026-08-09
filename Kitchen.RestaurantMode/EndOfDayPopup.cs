using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000104 RID: 260
	public class EndOfDayPopup : PopupManager
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000F519 File Offset: 0x0000D719
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.EndDayPopup;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000F51D File Offset: 0x0000D71D
		public override bool UpdatePopup(Entity popup)
		{
			return false;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000F520 File Offset: 0x0000D720
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreatePopup(ViewType.EndOfDayPopup, PopupLocation.Centre, PopupType.EndDayPopup);
			base.CopyData<CPopupEndDayData>(request, entity);
			return entity;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000F554 File Offset: 0x0000D754
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
