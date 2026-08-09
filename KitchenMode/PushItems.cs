using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000CE RID: 206
	[UpdateBefore(typeof(InteractionGroup))]
	[UpdateAfter(typeof(ApplyItemProcesses))]
	public class PushItems : GameSystemBase
	{
		// Token: 0x06000156 RID: 342 RVA: 0x000089EC File Offset: 0x00006BEC
		protected override void Initialise()
		{
			base.Initialise();
			this.Pushers = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CConveyCooldown),
				typeof(CConveyPushItems),
				typeof(CItemHolder),
				typeof(CPosition)
			}).None(new ComponentType[] { typeof(CDisableAutomation) }) });
			QueryHelper queryHelper = new QueryHelper().All(new ComponentType[] { typeof(CConveyPushItems) }).None(new ComponentType[] { typeof(CDisableAutomation) });
			base.RequireForUpdate(base.GetEntityQuery(new EntityQueryDesc[] { queryHelper }));
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008B08 File Offset: 0x00006D08
		protected override void OnUpdate()
		{
			using (EntityContext entityContext = EntityContext.WithTemporaryBuffer(base.EntityManager))
			{
				float deltaTime = base.Time.DeltaTime;
				float num = (base.HasStatus(RestaurantStatus.HalloweenTrickSlowConveyors) ? 0.5f : 1f);
				this._UsedTiles.Clear();
				this.PushedEntities.Clear();
				using (NativeArray<Entity> nativeArray = this.Pushers.ToEntityArray(Allocator.Temp))
				{
					foreach (Entity entity in this.ByPosition(nativeArray))
					{
						CConveyCooldown cconveyCooldown;
						CConveyPushItems cconveyPushItems;
						CItemHolder citemHolder;
						CPosition cposition;
						if (base.Require<CConveyCooldown>(entity, out cconveyCooldown) && base.Require<CConveyPushItems>(entity, out cconveyPushItems) && base.Require<CItemHolder>(entity, out citemHolder) && (!(citemHolder.HeldItem != default(Entity)) || !this.PushedEntities.Contains(citemHolder.HeldItem)) && base.Require<CPosition>(entity, out cposition) && cconveyPushItems.Push && cconveyPushItems.State != CConveyPushItems.ConveyState.Grab)
						{
							try
							{
								if (cconveyCooldown.Remaining > 0f || !base.HasComponent<CItem>(citemHolder.HeldItem))
								{
									cconveyPushItems.State = CConveyPushItems.ConveyState.None;
									cconveyPushItems.Progress = 0f;
								}
								else
								{
									bool flag = false;
									bool flag2 = false;
									Orientation orientation = Orientation.Up;
									CConveyPushRotatable cconveyPushRotatable;
									if (base.Require<CConveyPushRotatable>(entity, out cconveyPushRotatable) && cconveyPushRotatable.Target != Orientation.Null)
									{
										orientation = cconveyPushRotatable.Target;
									}
									Vector3 vector = cposition.Rotation.RotateOrientation(orientation).ToOffset() * (float)(cconveyPushItems.Reversed ? (-1) : 1);
									Vector3 vector2 = vector + cposition;
									Entity occupant = base.TileManager.GetOccupant(vector2, OccupancyLayer.Default);
									if (!this._UsedTiles.Contains(vector + cposition))
									{
										Entity heldItem = citemHolder.HeldItem;
										CItemUndergoingProcess citemUndergoingProcess;
										if (cconveyPushItems.IgnoreProcessingItems && base.EntityManager.RequireComponent(citemHolder.HeldItem, out citemUndergoingProcess) && !citemUndergoingProcess.IsBad)
										{
											flag2 = false;
										}
										else if (base.TileManager.CanReach(cposition, vector + cposition, false) && !base.HasComponent<CPreventItemTransfer>(occupant))
										{
											CItemProvider citemProvider;
											CRefreshesSpecificProvider crefreshesSpecificProvider;
											if (!flag && entityContext.Require<CItemProvider>(occupant, out citemProvider) && citemProvider.AllowRefreshes && citemProvider.Available == 0 && entityContext.Has<CRefreshesProviderQuantity>(citemHolder.HeldItem) && (!entityContext.Require<CRefreshesSpecificProvider>(citemHolder.HeldItem, out crefreshesSpecificProvider) || crefreshesSpecificProvider.Item == citemProvider.ProvidedItem))
											{
												flag = true;
												if (cconveyPushItems.Progress < cconveyPushItems.Delay)
												{
													cconveyPushItems.Progress += num * deltaTime;
													flag2 = true;
												}
												else
												{
													this._UsedTiles.Add(vector2);
													cconveyPushItems.Progress = 0f;
													citemProvider.Available = citemProvider.Maximum;
													entityContext.Set<CItemProvider>(occupant, citemProvider);
													entityContext.Destroy(citemHolder.HeldItem);
													citemHolder.HeldItem = default(Entity);
													cconveyCooldown.Remaining = cconveyCooldown.Total;
													cconveyPushItems.State = CConveyPushItems.ConveyState.None;
												}
											}
											CItemHolder citemHolder2;
											if (!flag && entityContext.Require<CItemHolder>(occupant, out citemHolder2))
											{
												CItem component = base.GetComponent<CItem>(citemHolder.HeldItem);
												bool flag3;
												if (base.HasComponent<CItemHolderFilter>(occupant))
												{
													CItemHolderFilter component2 = base.GetComponent<CItemHolderFilter>(occupant);
													flag3 = !component2.NoDirectInsertion && component2.AllowCategory(component.Category);
												}
												else
												{
													flag3 = component.Category == ItemCategory.Generic;
												}
												CItemHolderOnlySpecificItem citemHolderOnlySpecificItem;
												if (base.Require<CItemHolderOnlySpecificItem>(occupant, out citemHolderOnlySpecificItem))
												{
													flag3 &= component.ID == citemHolderOnlySpecificItem.ItemID;
												}
												if (citemHolder2.HeldItem == default(Entity) && !base.HasComponent<CPreventItemTransfer>(occupant) && flag3)
												{
													flag = true;
													if (cconveyPushItems.Progress < cconveyPushItems.Delay)
													{
														cconveyPushItems.Progress += num * deltaTime;
														flag2 = true;
													}
													else
													{
														this._UsedTiles.Add(vector2);
														cconveyPushItems.Progress = 0f;
														entityContext.UpdateHolder(citemHolder.HeldItem, occupant);
														cconveyCooldown.Remaining = cconveyCooldown.Total;
														cconveyPushItems.State = CConveyPushItems.ConveyState.None;
														citemHolder.HeldItem = default(Entity);
													}
												}
											}
											if (!flag && base.HasComponent<CItemProvider>(occupant))
											{
												CItem component3 = base.GetComponent<CItem>(citemHolder.HeldItem);
												Item item;
												if (!base.Data.TryGet<Item>(component3, out item, true))
												{
													continue;
												}
												CItemProvider component4 = base.GetComponent<CItemProvider>(occupant);
												bool flag4 = base.HasComponent<CDynamicItemProvider>(occupant);
												bool flag5 = !component4.PreventReturns;
												bool flag6 = (component4.ProvidedItem == component3.ID && component4.ProvidedComponents.IsEquivalent(component3.Items, false)) || (flag4 && component4.Available == 0);
												bool flag7 = component4.Maximum <= 0 || component4.Available != component4.Maximum;
												if (flag5 && flag6 && flag7)
												{
													bool flag8 = true;
													if (component4.Available == 0 && flag4)
													{
														ItemStorage itemStorageFlags = item.ItemStorageFlags;
														ItemStorage storageFlags = base.GetComponent<CDynamicItemProvider>(occupant).StorageFlags;
														if (!itemStorageFlags.HasFlag(storageFlags))
														{
															flag8 = false;
														}
													}
													if (flag8)
													{
														flag = true;
														if (cconveyPushItems.Progress < cconveyPushItems.Delay)
														{
															cconveyPushItems.Progress += num * deltaTime;
															flag2 = true;
														}
														else
														{
															this._UsedTiles.Add(vector2);
															cconveyPushItems.Progress = 0f;
															component4.Available++;
															component4.ProvidedItem = component3.ID;
															component4.ProvidedComponents = component3.Items;
															entityContext.Set<CItemProvider>(occupant, component4);
															entityContext.Destroy(citemHolder.HeldItem);
															citemHolder.HeldItem = default(Entity);
															cconveyCooldown.Remaining = cconveyCooldown.Total;
															cconveyPushItems.State = CConveyPushItems.ConveyState.None;
														}
													}
												}
											}
											if (!flag && base.HasComponent<CApplianceBin>(occupant))
											{
												CApplianceBin component5 = base.GetComponent<CApplianceBin>(occupant);
												if (component5.CurrentAmount < component5.Capacity)
												{
													Item item2;
													if (!GameData.Main.TryGet<Item>(base.GetComponent<CItem>(citemHolder.HeldItem), out item2, true))
													{
														continue;
													}
													if (!item2.IsIndisposable && item2.DisposesTo == null)
													{
														flag = true;
														if (cconveyPushItems.Progress < cconveyPushItems.Delay)
														{
															cconveyPushItems.Progress += num * deltaTime;
															flag2 = true;
														}
														else
														{
															this._UsedTiles.Add(vector2);
															cconveyPushItems.Progress = 0f;
															entityContext.Destroy(citemHolder.HeldItem);
															citemHolder.HeldItem = default(Entity);
															component5.CurrentAmount++;
															entityContext.Set<CApplianceBin>(occupant, component5);
															cconveyCooldown.Remaining = cconveyCooldown.Total;
															cconveyPushItems.State = CConveyPushItems.ConveyState.None;
														}
													}
												}
											}
										}
										if (flag)
										{
											this.PushedEntities.Add(heldItem);
										}
										if (flag2)
										{
											cconveyPushItems.State = CConveyPushItems.ConveyState.Push;
											CItemUndergoingProcess citemUndergoingProcess2;
											if (base.Require<CItemUndergoingProcess>(heldItem, out citemUndergoingProcess2) && citemUndergoingProcess2.Process != AssetReference.CoolOffProcess)
											{
												entityContext.Remove<CItemUndergoingProcess>(heldItem);
											}
										}
										else
										{
											cconveyPushItems.State = CConveyPushItems.ConveyState.None;
											cconveyPushItems.Progress = 0f;
										}
									}
								}
							}
							finally
							{
								entityContext.Set<CConveyCooldown>(entity, cconveyCooldown);
								entityContext.Set<CConveyPushItems>(entity, cconveyPushItems);
								entityContext.Set<CItemHolder>(entity, citemHolder);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000933C File Offset: 0x0000753C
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

		// Token: 0x0600015A RID: 346 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400019B RID: 411
		private EntityQuery Pushers;

		// Token: 0x0400019C RID: 412
		private List<IntVector3> _UsedTiles = new List<IntVector3>();

		// Token: 0x0400019D RID: 413
		public HashSet<Entity> PushedEntities = new HashSet<Entity>();

		// Token: 0x0400019E RID: 414
		private List<ValueTuple<int, CPosition>> Positions = new List<ValueTuple<int, CPosition>>();
	}
}
