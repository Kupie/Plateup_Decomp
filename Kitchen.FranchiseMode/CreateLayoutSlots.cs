using System;
using System.Collections.Generic;
using KitchenData;
using Platforms;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000B2 RID: 178
	[UpdateAfter(typeof(CreateOffice))]
	public class CreateLayoutSlots : FranchiseFirstFrameSystem
	{
		// Token: 0x060001E6 RID: 486 RVA: 0x0000C471 File Offset: 0x0000A671
		protected override void Initialise()
		{
			base.Initialise();
			this.LayoutSizeUpgrades = base.GetEntityQuery(new ComponentType[] { typeof(CUpgradeExtraLayout) });
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000C4A4 File Offset: 0x0000A6A4
		protected override void OnUpdate()
		{
			if (PlatformSettings.DebugQuickLoadLobby)
			{
				return;
			}
			Vector3 office = LobbyPositionAnchors.Office;
			List<Vector3> list = new List<Vector3>
			{
				new Vector3(-2f, 0f, -5f),
				new Vector3(-3f, 0f, -5f),
				new Vector3(-4f, 0f, -5f),
				new Vector3(-4f, 0f, -4f)
			};
			for (int i = 0; i < Mathf.Min(4, 2 + this.LayoutSizeUpgrades.CalculateEntityCount()); i++)
			{
				this.CreateMapSource(office + list[i]);
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000C560 File Offset: 0x0000A760
		private void CreateMapSource(Vector3 location)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition),
				typeof(CItemHolder),
				typeof(CreateLayoutSlots.CLayoutSlot)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = AssetReference.LayoutPedestal
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location));
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001C2 RID: 450
		private EntityQuery LayoutSizeUpgrades;

		// Token: 0x020000B3 RID: 179
		public struct CLayoutSlot : IComponentData
		{
		}
	}
}
