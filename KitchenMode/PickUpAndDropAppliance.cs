using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000200 RID: 512
	public class PickUpAndDropAppliance : ApplianceInteractionSystem
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00003F02 File Offset: 0x00002102
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Grab;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool UseImmediateContext
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00015E30 File Offset: 0x00014030
		protected override bool BeforeRun()
		{
			base.BeforeRun();
			if (!base.Has<SLayout>())
			{
				return false;
			}
			this.CachedBounds = base.Bounds;
			Vector3 frontDoor = base.GetFrontDoor(false);
			this.ReservedTiles.Clear();
			base.GetReservedTiles(this.ReservedTiles);
			this.CachedBounds.Encapsulate(frontDoor + new Vector3(0f, 0f, -2f));
			this.CachedBounds.Expand(0.5f);
			this.MadeChanges = false;
			return true;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00015EB8 File Offset: 0x000140B8
		protected override void AfterRun()
		{
			base.AfterRun();
			if (this.MadeChanges)
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequireStartDayWarningRecalculation) });
				if (!base.HasSingleton<SPerformTableUpdate>())
				{
					base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
				}
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00015F31 File Offset: 0x00014131
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CPosition>(data.Interactor, out this.Position) && base.Require<CItemHolder>(data.Interactor, out this.Holder) && this.Perform(ref data, false);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00015F67 File Offset: 0x00014167
		protected override void Perform(ref InteractionData data)
		{
			this.Perform(ref data, data.ShouldAct);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00015F78 File Offset: 0x00014178
		protected virtual bool Perform(ref InteractionData data, bool should_act)
		{
			CAttemptingInteraction attempt = data.Attempt;
			bool flag = false;
			if (this.Holder.HeldItem != default(Entity))
			{
				bool flag2 = this.PerformDrop(data.Context, data.Interactor, ref attempt, this.Holder, this.Position, data.ShouldAct && should_act);
				flag = flag || flag2;
				if (flag2 && should_act)
				{
					CSoundEvent.Create(base.EntityManager, SoundEvent.PlayerItemDrop);
				}
			}
			else
			{
				bool flag3 = this.PerformPickUp(data.Context, data.Interactor, ref attempt, in this.Position, data.ShouldAct && should_act, OccupancyLayer.Default);
				flag = flag || flag3;
				if (flag3 && should_act)
				{
					CSoundEvent.Create(base.EntityManager, SoundEvent.PlayerItemPickUp);
				}
			}
			if (should_act)
			{
				this.MadeChanges = this.MadeChanges || flag;
			}
			return flag;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001603C File Offset: 0x0001423C
		protected bool IsHeldItemFloorOccupier(Entity item)
		{
			CAppliance cappliance;
			return base.Require<CAppliance>(item, out cappliance) && cappliance.Layer == OccupancyLayer.Floor;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00016060 File Offset: 0x00014260
		protected bool PerformDrop(EntityContext ctx, Entity player, ref CAttemptingInteraction interact, CItemHolder player_holder, CPosition pos, bool should_act)
		{
			EntityManager entityManager = base.EntityManager;
			bool flag = false;
			if (!base.TileManager.CanReach(pos, interact.Location, false))
			{
				return false;
			}
			if (base.GetFrontDoor(false).IsSameTile(interact.Location))
			{
				return false;
			}
			if (base.GetFrontDoor(true).IsSameTile(interact.Location))
			{
				return false;
			}
			if (!this.CachedBounds.Contains(interact.Location))
			{
				return false;
			}
			CLayoutRoomTile tile = base.TileManager.GetTile(interact.Location);
			Vector3 vector = interact.Location.Rounded();
			using (List<Vector3>.Enumerator enumerator = this.ReservedTiles.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsSameTile(vector))
					{
						return false;
					}
				}
			}
			Quaternion quaternion = Quaternion.identity;
			Entity heldItem = player_holder.HeldItem;
			CAppliance cappliance;
			if (!entityManager.RequireComponent(heldItem, out cappliance))
			{
				return false;
			}
			OccupancyLayer layer = cappliance.Layer;
			bool flag2 = false;
			Orientation[] preferredRotations = OrientationHelpers.PreferredRotations;
			int i = 0;
			while (i < preferredRotations.Length)
			{
				Orientation orientation = preferredRotations[i];
				Vector3 vector2 = orientation.ToOffset();
				if (base.TileManager.GetRoom(vector + vector2) != tile.RoomID)
				{
					flag2 = !tile.CanReach(orientation);
					if (!base.Has<CApplianceBlueprint>(heldItem))
					{
						quaternion = orientation.ToRotation();
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			bool flag3 = tile.RoomID == 0;
			if (flag3 && base.HasComponent<CUnsellableAppliance>(heldItem))
			{
				return false;
			}
			if (!flag3 && base.HasComponent<CMustHaveWall>(heldItem) && !flag2)
			{
				return flag;
			}
			bool flag4 = false;
			Entity entity = base.TileManager.GetOccupant(vector, layer);
			if (entity != default(Entity) && !base.HasComponent<CAllowPlacingOver>(entity))
			{
				if (!this.PerformPickUp(ctx, player, ref interact, in pos, false, layer))
				{
					return false;
				}
				flag4 = true;
			}
			if (layer == OccupancyLayer.Floor && !flag4)
			{
				entity = base.TileManager.GetOccupant(vector, OccupancyLayer.Default);
				if (entity != default(Entity) && !base.HasComponent<CAllowPlacingOver>(entity) && !this.PerformPickUp(ctx, player, ref interact, in pos, false, OccupancyLayer.Default))
				{
					return false;
				}
				flag4 = true;
			}
			flag = true;
			if (should_act)
			{
				CPosition cposition = CPosition.Rounded(vector);
				cposition.Rotation = quaternion;
				ctx.Remove<CHeldAppliance>(heldItem);
				ctx.Remove<CHeldBy>(heldItem);
				ctx.Add<CRemoveView>(heldItem);
				ctx.Set<CRequiresView>(heldItem, new CRequiresView
				{
					Type = ViewType.Appliance
				});
				ctx.Set<CPosition>(heldItem, cposition);
				if (flag4)
				{
					this.PerformPickUp(ctx, player, ref interact, in pos, true, layer);
				}
				else
				{
					ctx.Set<CItemHolder>(player, default(CItemHolder));
				}
				base.TileManager.SetOccupant(vector, heldItem, OccupancyLayer.Default);
			}
			return flag;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00016350 File Offset: 0x00014550
		protected bool PerformPickUp(EntityContext ctx, Entity player, ref CAttemptingInteraction interact, in CPosition pos, bool should_act, OccupancyLayer layer)
		{
			EntityManager entityManager = base.EntityManager;
			bool flag = false;
			Entity entity = default(Entity);
			if (!base.TileManager.CanReach(pos, interact.Location, false))
			{
				return flag;
			}
			if (layer == OccupancyLayer.Default)
			{
				entity = base.TileManager.GetPrimaryOccupant(interact.Location);
			}
			else
			{
				entity = base.TileManager.GetOccupant(interact.Location, layer);
			}
			if (entity == default(Entity))
			{
				entity = interact.Target;
				CPosition cposition;
				if (!base.Require<CPosition>(entity, out cposition) || !cposition.Position.IsSameTile(interact.Location))
				{
					return false;
				}
			}
			CAppliance cappliance;
			if (entityManager.RequireComponent(entity, out cappliance))
			{
				if (base.HasComponent<CHeldAppliance>(entity))
				{
					return flag;
				}
				if (base.HasComponent<CImmovable>(entity))
				{
					return flag;
				}
				if (should_act)
				{
					ctx.Add<CHeldAppliance>(entity);
					ctx.Add<CHeldBy>(entity);
					ctx.Add<CRemoveView>(entity);
					ctx.Set<CRequiresView>(entity, new CRequiresView
					{
						Type = ViewType.HeldAppliance
					});
					ctx.Set<CHeldBy>(entity, new CHeldBy
					{
						Holder = player
					});
					ctx.Set<CPosition>(entity, CPosition.Hidden);
					ctx.Set<CItemHolder>(player, new CItemHolder
					{
						HeldItem = entity
					});
					base.TileManager.SetOccupant(interact.Location, default(Entity), cappliance.Layer);
				}
				flag = true;
				interact.Result = (should_act ? InteractionResult.Performed : InteractionResult.Possible);
			}
			return flag;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000164ED File Offset: 0x000146ED
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400048E RID: 1166
		protected Bounds CachedBounds;

		// Token: 0x0400048F RID: 1167
		protected bool MadeChanges;

		// Token: 0x04000490 RID: 1168
		protected CPosition Position;

		// Token: 0x04000491 RID: 1169
		protected CItemHolder Holder;

		// Token: 0x04000492 RID: 1170
		protected List<Vector3> ReservedTiles = new List<Vector3>();
	}
}
