using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001B5 RID: 437
	public abstract class PopupManager : GenericSystemBase
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060005A7 RID: 1447
		public abstract PopupType ManagedType { get; }

		// Token: 0x060005A8 RID: 1448
		public abstract bool UpdatePopup(Entity popup);

		// Token: 0x060005A9 RID: 1449
		public abstract Entity CreateNewPopup(Entity request);

		// Token: 0x060005AA RID: 1450 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void OnUpdate()
		{
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00017104 File Offset: 0x00015304
		protected bool CopyData<T>(Entity request, Entity popup) where T : struct, IManagedPopupData
		{
			T t;
			if (!base.Require<T>(request, out t))
			{
				return false;
			}
			base.EntityManager.AddComponentData<T>(popup, t);
			return true;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
