using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000C4 RID: 196
	[UpdateAfter(typeof(ApplyItemProcesses))]
	[UpdateAfter(typeof(GroupReceiveBonus))]
	[UpdateAfter(typeof(GroupReceiveDrink))]
	[UpdateAfter(typeof(PushItems))]
	[UpdateBefore(typeof(InteractionGroup))]
	public class GrabItems : GameSystemBase
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00007AB8 File Offset: 0x00005CB8
		protected override void Initialise()
		{
			base.Initialise();
			this.Grabbers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CConveyCooldown),
				typeof(CConveyPushItems),
				typeof(CItemHolder),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(CDisableAutomation) }) });
			QueryHelper queryHelper = new QueryHelper().All(new ComponentType[] { typeof(CConveyPushItems) }).None(new ComponentType[] { typeof(CDisableAutomation) });
			base.RequireForUpdate(base.GetEntityQuery(new EntityQueryDesc[] { queryHelper }));
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007BD4 File Offset: 0x00005DD4
		protected override void OnUpdate()
		{
			using (EntityContext entityContext = EntityContext.WithTemporaryBuffer(base.EntityManager))
			{
				using (NativeArray<Entity> nativeArray = this.Grabbers.ToEntityArray(Allocator.Temp))
				{
					float num = (base.HasStatus(RestaurantStatus.HalloweenTrickSlowConveyors) ? 0.5f : 1f);
					float deltaTime = base.Time.DeltaTime;
					this._UsedTiles.Clear();
					HashSet<Entity> pushedEntities = base.World.GetExistingSystem<PushItems>().PushedEntities;
					foreach (Entity entity in this.ByPosition(nativeArray))
					{
						CConveyCooldown cconveyCooldown;
						CConveyPushItems cconveyPushItems;
						CItemHolder citemHolder;
						CPosition cposition;
						if (base.Require<CConveyCooldown>(entity, out cconveyCooldown) && base.Require<CConveyPushItems>(entity, out cconveyPushItems) && base.Require<CItemHolder>(entity, out citemHolder) && base.Require<CPosition>(entity, out cposition) && cconveyPushItems.Grab && cconveyPushItems.State != CConveyPushItems.ConveyState.Push && cconveyCooldown.Remaining <= 0f)
						{
							try
							{
								CItem citem;
								if (base.Require<CItem>(citemHolder.HeldItem, out citem))
								{
									if (cconveyPushItems.State == CConveyPushItems.ConveyState.Grab)
									{
										if (cconveyPushItems.Progress < cconveyPushItems.Delay)
										{
											cconveyPushItems.Progress += num * deltaTime;
											if (base.Has<CItemUndergoingProcess>(citemHolder.HeldItem))
											{
												entityContext.Remove<CItemUndergoingProcess>(citemHolder.HeldItem);
											}
										}
										else
										{
											cconveyPushItems.Progress = 0f;
											cconveyPushItems.State = CConveyPushItems.ConveyState.None;
											cconveyCooldown.Remaining = cconveyCooldown.Total;
											entityContext.Set<CConveyCooldown>(entity, cconveyCooldown);
										}
									}
								}
								else
								{
									cconveyPushItems.State = CConveyPushItems.ConveyState.None;
									Vector3 vector = cposition.Forward(-1f) + cposition;
									if (!this._UsedTiles.Contains(vector))
									{
										if (base.TileManager.CanReach(cposition, vector, false))
										{
											Entity occupant = base.TileManager.GetOccupant(vector, OccupancyLayer.Default);
											if (!base.HasComponent<CPreventItemTransfer>(occupant))
											{
												CConveyPushItems cconveyPushItems2;
												if (!base.Require<CConveyPushItems>(occupant, out cconveyPushItems2) || cconveyPushItems2.State == CConveyPushItems.ConveyState.None || (cconveyPushItems.GrabSpecificType && cconveyPushItems2.State != CConveyPushItems.ConveyState.Grab))
												{
													if (this.AttemptGrabHolder(occupant, entityContext, entity, pushedEntities, ref cconveyPushItems) || this.AttemptGrabFromProvider(occupant, entityContext, entity, ref cconveyPushItems))
													{
														pushedEntities.Add(citemHolder.HeldItem);
														this._UsedTiles.Add(vector);
													}
												}
											}
										}
									}
								}
							}
							finally
							{
								entityContext.Set<CConveyPushItems>(entity, cconveyPushItems);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007EE0 File Offset: 0x000060E0
		private bool AttemptGrabHolder(Entity target, EntityContext ctx, Entity e, HashSet<Entity> blocked_entities, ref CConveyPushItems grab)
		{
			CItemHolder citemHolder;
			if (!base.Require<CItemHolder>(target, out citemHolder))
			{
				return false;
			}
			if (citemHolder.HeldItem == default(Entity))
			{
				return false;
			}
			if (!grab.GrabSpecificType && blocked_entities.Contains(citemHolder.HeldItem))
			{
				return false;
			}
			if (base.Has<CPreventItemTransfer>(target))
			{
				return false;
			}
			bool flag = false;
			CItemUndergoingProcess citemUndergoingProcess;
			if (grab.IgnoreProcessingItems && base.EntityManager.RequireComponent(citemHolder.HeldItem, out citemUndergoingProcess))
			{
				flag = citemUndergoingProcess.Process == AssetReference.CoolOffProcess;
				if (!citemUndergoingProcess.IsBad)
				{
					return false;
				}
			}
			if (base.Has<CChangeItemType>(citemHolder))
			{
				return false;
			}
			CItem citem;
			if (grab.GrabSpecificType && grab.SpecificType != 0 && base.EntityManager.RequireComponent(citemHolder.HeldItem, out citem) && (citem.ID != grab.SpecificType || !citem.Items.IsEquivalent(grab.SpecificComponents, false)))
			{
				return false;
			}
			ctx.UpdateHolder(citemHolder.HeldItem, e);
			if (!flag)
			{
				ctx.Remove<CItemUndergoingProcess>(citemHolder.HeldItem);
			}
			grab.Progress = 0f;
			grab.State = CConveyPushItems.ConveyState.Grab;
			return true;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008000 File Offset: 0x00006200
		private bool AttemptGrabFromProvider(Entity target, EntityContext ctx, Entity e, ref CConveyPushItems grab)
		{
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(target, out citemProvider))
			{
				return false;
			}
			if (citemProvider.DirectInsertionOnly)
			{
				return false;
			}
			if (citemProvider.Available == 0 && citemProvider.Maximum != 0)
			{
				return false;
			}
			if (grab.GrabSpecificType && grab.SpecificType != 0 && (citemProvider.ProvidedItem != grab.SpecificType || !citemProvider.ProvidedComponents.IsEquivalent(grab.SpecificComponents, false)))
			{
				return false;
			}
			if (citemProvider.Maximum > 0)
			{
				citemProvider.Available--;
				ctx.Set<CItemProvider>(target, citemProvider);
			}
			Entity entity = ctx.CreateItemGroup(citemProvider.ProvidedItem, citemProvider.ProvidedComponents, false, false);
			ctx.UpdateHolder(entity, e);
			grab.Progress = 0f;
			grab.State = CConveyPushItems.ConveyState.Grab;
			return true;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000080BF File Offset: 0x000062BF
		private IEnumerable<Entity> ByPosition(NativeArray<Entity> entities)
		{
			this.Positions.Clear();
			for (int i = 0; i < entities.Length; i++)
			{
				CPosition cposition;
				if (base.Require<CPosition>(entities[i], out cposition))
				{
					this.Positions.Add(new ValueTuple<int, CPosition>(i, cposition));
				}
			}
			this.Positions.Sort(delegate(ValueTuple<int, CPosition> a, ValueTuple<int, CPosition> b)
			{
				int num = b.Item2.Position.x.CompareTo(a.Item2.Position.x);
				if (num != 0)
				{
					return num;
				}
				num = b.Item2.Position.y.CompareTo(a.Item2.Position.y);
				if (num != 0)
				{
					return num;
				}
				return b.Item2.Position.z.CompareTo(a.Item2.Position.z);
			});
			foreach (ValueTuple<int, CPosition> valueTuple in this.Positions)
			{
				yield return entities[valueTuple.Item1];
			}
			List<ValueTuple<int, CPosition>>.Enumerator enumerator = default(List<ValueTuple<int, CPosition>>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000177 RID: 375
		private EntityQuery Grabbers;

		// Token: 0x04000178 RID: 376
		private List<IntVector3> _UsedTiles = new List<IntVector3>();

		// Token: 0x04000179 RID: 377
		private List<ValueTuple<int, CPosition>> Positions = new List<ValueTuple<int, CPosition>>();
	}
}
