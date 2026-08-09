using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001B7 RID: 439
	public class ManagePopups : GenericSystemBase
	{
		// Token: 0x060005B2 RID: 1458 RVA: 0x00017174 File Offset: 0x00015374
		protected override void Initialise()
		{
			base.Initialise();
			this.Requests = base.GetEntityQuery(new ComponentType[] { typeof(ManagePopups.CPopupRequest) });
			this.Popups = base.GetEntityQuery(new ComponentType[] { typeof(ManagePopups.CManagedPopup) });
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000171D8 File Offset: 0x000153D8
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			foreach (ComponentSystemBase componentSystemBase in base.World.Systems)
			{
				PopupManager popupManager = componentSystemBase as PopupManager;
				if (popupManager != null)
				{
					this.Managers.Add(popupManager.ManagedType, popupManager);
				}
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001724C File Offset: 0x0001544C
		protected override void OnUpdate()
		{
			using (NativeArray<ManagePopups.CManagedPopup> nativeArray = this.Popups.ToComponentDataArray<ManagePopups.CManagedPopup>(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.Popups.ToEntityArray(Allocator.Temp))
				{
					for (int i = 0; i < nativeArray2.Length; i++)
					{
						PopupManager popupManager;
						if (this.Managers.TryGetValue(nativeArray[i].PopupType, out popupManager))
						{
							if (popupManager.UpdatePopup(nativeArray2[i]))
							{
								base.SetComponent<CPopup>(nativeArray2[i], new CPopup
								{
									Dismiss = true
								});
							}
						}
						else
						{
							Debug.LogWarning(string.Format("Unmanaged popup present with identifier {0} (entity {1})", nativeArray[i].PopupType, nativeArray2[i]));
							base.SetComponent<CPopup>(nativeArray2[i], new CPopup
							{
								Dismiss = true
							});
						}
					}
					using (NativeArray<ManagePopups.CPopupRequest> nativeArray3 = this.Requests.ToComponentDataArray<ManagePopups.CPopupRequest>(Allocator.Temp))
					{
						using (NativeArray<Entity> nativeArray4 = this.Requests.ToEntityArray(Allocator.Temp))
						{
							for (int j = 0; j < nativeArray4.Length; j++)
							{
								PopupManager popupManager2;
								if (this.Managers.TryGetValue(nativeArray3[j].PopupType, out popupManager2))
								{
									popupManager2.CreateNewPopup(nativeArray4[j]);
								}
								else
								{
									Debug.LogWarning(string.Format("Unmanaged popup requested with identifier {0} (entity {1})", nativeArray[j].PopupType, nativeArray2[j]));
								}
							}
							base.EntityManager.DestroyEntity(this.Requests);
						}
					}
				}
			}
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040004C2 RID: 1218
		private EntityQuery Requests;

		// Token: 0x040004C3 RID: 1219
		private EntityQuery Popups;

		// Token: 0x040004C4 RID: 1220
		private readonly Dictionary<PopupType, PopupManager> Managers = new Dictionary<PopupType, PopupManager>();

		// Token: 0x020001B8 RID: 440
		public struct CManagedPopup : IComponentData
		{
			// Token: 0x040004C5 RID: 1221
			public PopupType PopupType;
		}

		// Token: 0x020001B9 RID: 441
		public struct CPopupRequest : IComponentData
		{
			// Token: 0x040004C6 RID: 1222
			public PopupType PopupType;
		}
	}
}
