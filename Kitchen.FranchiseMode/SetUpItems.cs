using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000F3 RID: 243
	[UpdateAfter(typeof(CreateOffice))]
	[UpdateAfter(typeof(CreateGarage))]
	[UpdateAfter(typeof(CreateGreenhouse))]
	public class SetUpItems : FranchiseSystem
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x0001084C File Offset: 0x0000EA4C
		protected override void Initialise()
		{
			base.Initialise();
			this.Slots = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPersistentItemStorageLocation),
				typeof(CPersistentItemSlot),
				typeof(CPosition),
				typeof(CItemHolder)
			}) });
			this.CreatingItems = base.GetEntityQuery(new ComponentType[] { typeof(CCreateItem) });
			this.ItemsSlotted = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPersistentItem),
				typeof(CPersistentItemSlot)
			}).None(new ComponentType[]
			{
				typeof(CItem),
				typeof(CCreateItem)
			}) });
			this.ItemsWithNoExtraPlacementInfo = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPersistentItem) }).None(new ComponentType[]
			{
				typeof(CItem),
				typeof(CCreateItem),
				typeof(CPersistentItemSlot),
				typeof(SetUpItems.CInInboxQueue)
			}) });
			this.Inboxes = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPersistentItemStorageLocation),
				typeof(CCrateInbox)
			}) });
			base.RequireForUpdate(this.Slots);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00010A9C File Offset: 0x0000EC9C
		protected override void OnUpdate()
		{
			using (EntityLookup<CPosition, CPersistentItemStorageLocation, CPersistentItemSlot> entityLookup = EntityLookup.Create<CPosition, CPersistentItemStorageLocation, CPersistentItemSlot>(this.Slots))
			{
				using (EntityLookup<CPersistentItem, CPersistentItemSlot, NullType> entityLookup2 = EntityLookup.Create<CPersistentItem, CPersistentItemSlot>(this.ItemsSlotted))
				{
					using (EntityLookup<CCreateItem, NullType, NullType> entityLookup3 = EntityLookup.Create<CCreateItem>(this.CreatingItems))
					{
						using (EntityLookup<CPersistentItemStorageLocation, CCrateInbox, NullType> entityLookup4 = EntityLookup.Create<CPersistentItemStorageLocation, CCrateInbox>(this.Inboxes))
						{
							this.UsedSlots.Clear();
							this.InboxMap.Clear();
							foreach (EntityData<CPersistentItemStorageLocation, CCrateInbox, NullType> entityData in entityLookup4.Iterate())
							{
								this.InboxMap[entityData.Value1.Type] = entityData.Entity;
								DynamicBuffer<CInboxQueue> dynamicBuffer;
								if (!base.Require<CInboxQueue>(entityData.Entity, out dynamicBuffer))
								{
									dynamicBuffer = base.EntityManager.AddBuffer<CInboxQueue>(entityData.Entity);
								}
							}
							foreach (EntityData<CCreateItem, NullType, NullType> entityData2 in entityLookup3.Iterate())
							{
								this.UsedSlots.Add(entityData2.Value1.Holder);
							}
							foreach (EntityData<CPersistentItem, CPersistentItemSlot, NullType> entityData3 in entityLookup2.Iterate())
							{
								SetUpItems.SlotResult slotResult = this.PlaceItemSlotted(entityData3, entityLookup);
								if (slotResult != SetUpItems.SlotResult.Success && slotResult == SetUpItems.SlotResult.FailNoSlot && entityLookup.Count > 0)
								{
									base.Unset<CPersistentItemSlot>(entityData3.Entity);
								}
							}
							using (EntityLookup<CPersistentItem, NullType, NullType> entityLookup5 = EntityLookup.Create<CPersistentItem>(this.ItemsWithNoExtraPlacementInfo))
							{
								foreach (EntityData<CPersistentItem, NullType, NullType> entityData4 in entityLookup5.Iterate())
								{
									if (this.InboxMap.ContainsKey(entityData4.Value1.Type) && this.AddToQueueIfMissing(this.InboxMap[entityData4.Value1.Type], entityData4.Entity))
									{
										base.Unset<CHeldBy>(entityData4);
										base.Set<SetUpItems.CInInboxQueue>(entityData4);
									}
								}
								foreach (EntityData<CPersistentItemStorageLocation, CCrateInbox, NullType> entityData5 in entityLookup4.Iterate())
								{
									Entity entity = this.FirstInQueue(entityData5);
									if (entity != default(Entity) && this.PlaceIntoInbox(entityData5, entity))
									{
										this.RemoveFirst(entityData5);
									}
									base.Set<CCrateInbox>(entityData5, new CCrateInbox
									{
										InboxAmount = this.CountQueue(entityData5)
									});
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00010DD0 File Offset: 0x0000EFD0
		private bool AddToQueueIfMissing(Entity inbox, Entity item)
		{
			DynamicBuffer<CInboxQueue> dynamicBuffer;
			if (!base.Require<CInboxQueue>(inbox, out dynamicBuffer))
			{
				dynamicBuffer = base.EntityManager.AddBuffer<CInboxQueue>(inbox);
			}
			using (NativeArray<CInboxQueue>.Enumerator enumerator = dynamicBuffer.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Item == item)
					{
						return false;
					}
				}
			}
			dynamicBuffer.Add(new CInboxQueue
			{
				Item = item
			});
			return true;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00010E60 File Offset: 0x0000F060
		private void RemoveFirst(Entity inbox)
		{
			DynamicBuffer<CInboxQueue> dynamicBuffer;
			if (!base.Require<CInboxQueue>(inbox, out dynamicBuffer))
			{
				dynamicBuffer = base.EntityManager.AddBuffer<CInboxQueue>(inbox);
			}
			if (dynamicBuffer.Length == 0)
			{
				return;
			}
			dynamicBuffer.RemoveAt(0);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00010E9C File Offset: 0x0000F09C
		private Entity FirstInQueue(Entity inbox)
		{
			DynamicBuffer<CInboxQueue> dynamicBuffer;
			if (!base.Require<CInboxQueue>(inbox, out dynamicBuffer))
			{
				dynamicBuffer = base.EntityManager.AddBuffer<CInboxQueue>(inbox);
			}
			if (dynamicBuffer.Length > 0)
			{
				return dynamicBuffer[0].Item;
			}
			return default(Entity);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		private int CountQueue(Entity inbox)
		{
			DynamicBuffer<CInboxQueue> dynamicBuffer;
			if (!base.Require<CInboxQueue>(inbox, out dynamicBuffer))
			{
				dynamicBuffer = base.EntityManager.AddBuffer<CInboxQueue>(inbox);
			}
			return dynamicBuffer.Length;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00010F18 File Offset: 0x0000F118
		private SetUpItems.SlotResult PlaceItemSlotted(EntityData<CPersistentItem, CPersistentItemSlot, NullType> item, EntityLookup<CPosition, CPersistentItemStorageLocation, CPersistentItemSlot> slots)
		{
			bool flag = false;
			CPersistentItemSlot value = item.Value2;
			if (value.SlotID != 0)
			{
				for (int i = 0; i < slots.Count; i++)
				{
					EntityData<CPosition, CPersistentItemStorageLocation, CPersistentItemSlot> entityData = slots.Get(i);
					if (entityData.Value2.Type == item.Value1.Type && entityData.Value3.SlotID == value.SlotID)
					{
						flag = true;
						CItemHolder citemHolder;
						if (!this.UsedSlots.Contains(entityData) && (!base.Require<CItemHolder>(entityData.Entity, out citemHolder) || !(citemHolder.HeldItem != default(Entity))))
						{
							this.UsedSlots.Add(entityData);
							base.Set<CCreateItem>(item, new CCreateItem
							{
								Holder = entityData,
								ID = item.Value1.ItemID
							});
							return SetUpItems.SlotResult.Success;
						}
					}
				}
			}
			else
			{
				base.Unset<CPersistentItemSlot>(item.Entity);
			}
			if (!flag)
			{
				return SetUpItems.SlotResult.FailNoSlot;
			}
			return SetUpItems.SlotResult.FailSlotUsed;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00011028 File Offset: 0x0000F228
		private bool PlaceIntoInbox(Entity inbox, Entity item)
		{
			CPersistentItem orDefault = base.GetOrDefault<CPersistentItem>(item);
			CItemHolder citemHolder;
			if ((base.Require<CItemHolder>(inbox, out citemHolder) && citemHolder.HeldItem != default(Entity)) || this.UsedSlots.Contains(inbox))
			{
				return false;
			}
			base.Unset<SetUpItems.CInInboxQueue>(item);
			this.UsedSlots.Add(inbox);
			base.Set<CCreateItem>(item, new CCreateItem
			{
				Holder = inbox,
				ID = orDefault.ItemID
			});
			base.Set<CItemHolder>(inbox, new CItemHolder
			{
				HeldItem = item
			});
			return true;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400027C RID: 636
		private EntityQuery Slots;

		// Token: 0x0400027D RID: 637
		private HashSet<Entity> UsedSlots = new HashSet<Entity>();

		// Token: 0x0400027E RID: 638
		private Dictionary<PersistentStorageType, Entity> InboxMap = new Dictionary<PersistentStorageType, Entity>();

		// Token: 0x0400027F RID: 639
		private EntityQuery CreatingItems;

		// Token: 0x04000280 RID: 640
		private EntityQuery ItemsSlotted;

		// Token: 0x04000281 RID: 641
		private EntityQuery ItemsWithNoExtraPlacementInfo;

		// Token: 0x04000282 RID: 642
		private EntityQuery Inboxes;

		// Token: 0x020000F4 RID: 244
		public struct CInInboxQueue : IComponentData
		{
		}

		// Token: 0x020000F5 RID: 245
		private enum SlotResult
		{
			// Token: 0x04000284 RID: 644
			Null,
			// Token: 0x04000285 RID: 645
			Success,
			// Token: 0x04000286 RID: 646
			FailNoSlot,
			// Token: 0x04000287 RID: 647
			FailSlotUsed
		}
	}
}
