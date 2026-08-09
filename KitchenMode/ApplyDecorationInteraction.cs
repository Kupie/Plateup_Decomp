using System;
using Kitchen.Layouts;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004EB RID: 1259
	[UpdateBefore(typeof(UpdateTakesDuration))]
	[UpdateInGroup(typeof(HighPriorityInteractionGroup))]
	public class ApplyDecorationInteraction : InteractionSystem
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00003F02 File Offset: 0x00002102
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Appliances;
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0003D8B1 File Offset: 0x0003BAB1
		protected override void Initialise()
		{
			base.Initialise();
			this.DecorChanges = base.GetEntityQuery(new ComponentType[] { typeof(CChangeDecorEvent) });
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0003D8E1 File Offset: 0x0003BAE1
		protected override bool BeforeRun()
		{
			this.ChangeDecorEvents = this.DecorChanges.ToComponentDataArray<CChangeDecorEvent>(Allocator.Temp);
			this.ChangeDecorEntities = this.DecorChanges.ToEntityArray(Allocator.Temp);
			return true;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0003D908 File Offset: 0x0003BB08
		protected override void AfterRun()
		{
			base.AfterRun();
			this.ChangeDecorEvents.Dispose();
			this.ChangeDecorEntities.Dispose();
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0003D928 File Offset: 0x0003BB28
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<CPosition>(data.Interactor, out this.InteractorPosition))
			{
				return false;
			}
			if (!base.Require<CItemHolder>(data.Interactor, out this.ItemHolder) || this.ItemHolder.HeldItem == default(Entity))
			{
				return false;
			}
			if (!base.Require<CApplyDecor>(this.ItemHolder.HeldItem, out this.ApplyDecor))
			{
				return false;
			}
			this.Tile = base.TileManager.GetTile(this.InteractorPosition);
			return LayoutHelpers.IsInside(this.Tile.Type, false);
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0003D9CC File Offset: 0x0003BBCC
		protected override void Perform(ref InteractionData data)
		{
			CApplyDecor applyDecor = this.ApplyDecor;
			int num = 0;
			for (int i = 0; i < this.ChangeDecorEvents.Length; i++)
			{
				CChangeDecorEvent cchangeDecorEvent = this.ChangeDecorEvents[i];
				Entity entity = this.ChangeDecorEntities[i];
				if (cchangeDecorEvent.RoomID == this.Tile.RoomID && cchangeDecorEvent.Type == applyDecor.Type)
				{
					num = cchangeDecorEvent.DecorID;
					data.Context.Destroy(entity);
				}
			}
			Entity entity2 = data.Context.CreateEntity();
			data.Context.Set<CChangeDecorEvent>(entity2, new CChangeDecorEvent
			{
				RoomID = this.Tile.RoomID,
				DecorID = applyDecor.ID,
				Type = applyDecor.Type
			});
			if (num == 0)
			{
				data.Context.Destroy(this.ItemHolder.HeldItem);
				data.Context.Set<CItemHolder>(data.Interactor, default(CItemHolder));
				return;
			}
			data.Context.Set<CApplyDecor>(this.ItemHolder.HeldItem, new CApplyDecor
			{
				Type = applyDecor.Type,
				ID = num
			});
			data.Context.Set<CDrawApplianceUsing>(this.ItemHolder.HeldItem, new CDrawApplianceUsing
			{
				DrawApplianceID = num
			});
			data.Context.Remove<CLinkedView>(this.ItemHolder.HeldItem);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000DBA RID: 3514
		private EntityQuery DecorChanges;

		// Token: 0x04000DBB RID: 3515
		private CPosition InteractorPosition;

		// Token: 0x04000DBC RID: 3516
		private CItemHolder ItemHolder;

		// Token: 0x04000DBD RID: 3517
		private CApplyDecor ApplyDecor;

		// Token: 0x04000DBE RID: 3518
		private CLayoutRoomTile Tile;

		// Token: 0x04000DBF RID: 3519
		private NativeArray<CChangeDecorEvent> ChangeDecorEvents;

		// Token: 0x04000DC0 RID: 3520
		private NativeArray<Entity> ChangeDecorEntities;
	}
}
