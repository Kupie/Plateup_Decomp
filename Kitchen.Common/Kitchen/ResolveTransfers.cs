using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002AF RID: 687
	[UpdateInGroup(typeof(ItemTransferResolve))]
	public class ResolveTransfers : GenericSystemBase
	{
		// Token: 0x0600086D RID: 2157 RVA: 0x00022AB3 File Offset: 0x00020CB3
		protected override void Initialise()
		{
			base.Initialise();
			this.Acceptances = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferAccept) });
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00022AE3 File Offset: 0x00020CE3
		public bool ResolveSend(SystemReference reference, out ISendTransfers system)
		{
			return this.SendTransfers.TryGetValue(reference, out system);
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00022AF4 File Offset: 0x00020CF4
		public override void PostInitialisation()
		{
			base.PostInitialisation();
			this.AcceptTransfers.Clear();
			this.SendTransfers.Clear();
			foreach (ComponentSystemBase componentSystemBase in base.World.Systems)
			{
				GenericSystemBase genericSystemBase = componentSystemBase as GenericSystemBase;
				if (genericSystemBase != null)
				{
					this.Register<GenericSystemBase>(genericSystemBase);
				}
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00022B74 File Offset: 0x00020D74
		private void Register<T>(T system) where T : GenericSystemBase
		{
			IAcceptTransfers acceptTransfers = system as IAcceptTransfers;
			if (acceptTransfers != null)
			{
				this.AcceptTransfers[system] = acceptTransfers;
				return;
			}
			ISendTransfers sendTransfers = system as ISendTransfers;
			if (sendTransfers == null)
			{
				return;
			}
			this.SendTransfers[system] = sendTransfers;
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00022BD0 File Offset: 0x00020DD0
		protected override void OnUpdate()
		{
			this.AcceptanceList.Clear();
			EntityContext entityContext = new EntityContext(base.EntityManager);
			this.BlockedEntities.Clear();
			using (NativeArray<Entity> nativeArray = this.Acceptances.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<CItemTransferAccept> nativeArray2 = this.Acceptances.ToComponentDataArray<CItemTransferAccept>(Allocator.Temp))
				{
					for (int i = 0; i < nativeArray2.Length; i++)
					{
						CItemTransferAccept citemTransferAccept = nativeArray2[i];
						CItemTransferProposal citemTransferProposal;
						if (base.Require<CItemTransferProposal>(citemTransferAccept.Proposal, out citemTransferProposal) && citemTransferProposal.Status == ItemTransferStatus.Accepted && citemTransferAccept.Status == ItemAcceptStatus.Accepted)
						{
							FlagSorter flagSorter = new FlagSorter(citemTransferProposal.Flags, citemTransferAccept.Flags);
							if (flagSorter.Sort(TransferFlags.Interaction))
							{
								flagSorter.SortEither(TransferFlags.OrderSatisfaction | TransferFlags.LooseSplit);
								flagSorter.SortEither(TransferFlags.PartialSatisfaction | TransferFlags.LooseSplit);
								flagSorter.SortEitherReversed(TransferFlags.LooseSplit);
								flagSorter.SortAcceptReversed(TransferFlags.OrderSatisfaction);
								flagSorter.SortAccept(TransferFlags.PartialSatisfaction);
								flagSorter.SortReversed(TransferFlags.Buffet);
								flagSorter.SortReversed(TransferFlags.TraySwapType);
								flagSorter.SortReversed(TransferFlags.ToolGrab);
								flagSorter.SortReversed(TransferFlags.ToolSlot);
								flagSorter.SortAcceptReversed(TransferFlags.ToolSlot);
								flagSorter.SortAccept(TransferFlags.Refresh);
								flagSorter.Sort(TransferFlags.Storage);
								flagSorter.SortAccept(TransferFlags.Storage);
								flagSorter.Sort(TransferFlags.Holder);
								flagSorter.SortAcceptReversed(TransferFlags.Provider);
								flagSorter.Sort(TransferFlags.Drop);
								flagSorter.SortAccept(TransferFlags.RequireMerge);
								flagSorter.Sort(TransferFlags.RequireMerge);
								flagSorter.SortAccept(TransferFlags.SpecialInteraction);
							}
							else
							{
								flagSorter.SortAcceptReversed(TransferFlags.OrderSatisfaction);
								flagSorter.SortAccept(TransferFlags.PartialSatisfaction);
								flagSorter.SortReversed(TransferFlags.Storage);
							}
							this.AcceptanceList.Add(new ResolveTransfers.Acceptance
							{
								Entity = nativeArray[i],
								Data = nativeArray2[i],
								Priority = flagSorter,
								IgnoreDuplication = ((citemTransferProposal.Flags & TransferFlags.LooseSplit) > TransferFlags.Null)
							});
						}
					}
					this.AcceptanceList.Sort(delegate(ResolveTransfers.Acceptance x, ResolveTransfers.Acceptance y)
					{
						if (x.Priority < y.Priority)
						{
							return 1;
						}
						if (y.Priority < x.Priority)
						{
							return -1;
						}
						return 0;
					});
					if (PlatformSettings.IsDebugBuild)
					{
						if (new HashSet<int>(from e in this.AcceptanceList
							where !e.IgnoreDuplication
							select e.Priority).Count < this.AcceptanceList.Count((ResolveTransfers.Acceptance e) => !e.IgnoreDuplication))
						{
							Debug.LogWarning("Found multiple acceptances with equal priority:");
							foreach (ResolveTransfers.Acceptance acceptance in this.AcceptanceList)
							{
								IAcceptTransfers acceptTransfers;
								this.AcceptTransfers.TryGetValue(acceptance.Data.ResolutionSystem, out acceptTransfers);
								Debug.LogWarning(string.Format("{0}: {1}", acceptance.Priority, acceptTransfers.GetType()));
							}
						}
					}
					foreach (ResolveTransfers.Acceptance acceptance2 in this.AcceptanceList)
					{
						CItemTransferAccept data = acceptance2.Data;
						Entity entity = acceptance2.Entity;
						CItemTransferProposal citemTransferProposal2;
						if (base.Require<CItemTransferProposal>(data.Proposal, out citemTransferProposal2))
						{
							if (citemTransferProposal2.Status == ItemTransferStatus.Resolved)
							{
								data.Status = ItemAcceptStatus.Conflicted;
								entityContext.Set<CItemTransferAccept>(acceptance2.Entity, data);
							}
							else if (citemTransferProposal2.Status == ItemTransferStatus.Accepted)
							{
								CTransferRequiresUnblockedEntity ctransferRequiresUnblockedEntity;
								ISendTransfers sendTransfers;
								IAcceptTransfers acceptTransfers2;
								if (this.IsBlocked(citemTransferProposal2.Source, citemTransferProposal2.Destination, citemTransferProposal2.Flags))
								{
									citemTransferProposal2.Status = ItemTransferStatus.Conflicted;
									entityContext.Set<CItemTransferProposal>(data.Proposal, citemTransferProposal2);
								}
								else if (base.Require<CTransferRequiresUnblockedEntity>(entity, out ctransferRequiresUnblockedEntity) && this.IsBlocked(ctransferRequiresUnblockedEntity.Entity))
								{
									citemTransferProposal2.Status = ItemTransferStatus.Conflicted;
									entityContext.Set<CItemTransferProposal>(data.Proposal, citemTransferProposal2);
								}
								else if (!this.SendTransfers.TryGetValue(citemTransferProposal2.ResolutionSystem, out sendTransfers) | !this.AcceptTransfers.TryGetValue(data.ResolutionSystem, out acceptTransfers2))
								{
									Debug.LogWarning(string.Format("Failed to find both resolvers for {0} (=> {1})/{2} (=> {3})", new object[] { citemTransferProposal2.ResolutionSystem, sendTransfers, data.ResolutionSystem, acceptTransfers2 }));
								}
								else
								{
									sendTransfers.SendTransfer(data.Proposal, entity, entityContext);
									if (!base.Has<CItem>(citemTransferProposal2.Item))
									{
										Debug.LogWarning(string.Format("Entity transfer failed from {0} to {1}", citemTransferProposal2.Source, citemTransferProposal2.Destination));
										citemTransferProposal2.Status = ItemTransferStatus.Failed;
										entityContext.Set<CItemTransferProposal>(data.Proposal, citemTransferProposal2);
									}
									else
									{
										citemTransferProposal2.Status = ItemTransferStatus.Resolved;
										entityContext.Set<CItemTransferProposal>(data.Proposal, citemTransferProposal2);
										Entity entity2;
										acceptTransfers2.AcceptTransfer(data.Proposal, entity, entityContext, out entity2);
										CInteractionTransferProposal cinteractionTransferProposal;
										if (base.Require<CInteractionTransferProposal>(data.Proposal, out cinteractionTransferProposal) && base.Has<CPlayer>(cinteractionTransferProposal.Interactor))
										{
											CToolUser ctoolUser;
											if (cinteractionTransferProposal.Interactor == citemTransferProposal2.Destination || (base.Require<CToolUser>(cinteractionTransferProposal.Interactor, out ctoolUser) && ctoolUser.CurrentTool == citemTransferProposal2.Destination))
											{
												CSoundEvent.Create(base.EntityManager, SoundEvent.PlayerItemPickUp);
											}
											else
											{
												CSoundEvent.Create(base.EntityManager, SoundEvent.PlayerItemDrop);
											}
										}
										if (entity2 != default(Entity))
										{
											sendTransfers.ReceiveResult(entity2, data.Proposal, entity, entityContext);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x0002323C File Offset: 0x0002143C
		protected bool IsBlocked(Entity e1)
		{
			return !this.BlockedEntities.Add(e1);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00023250 File Offset: 0x00021450
		protected bool IsBlocked(Entity source, Entity destination, TransferFlags source_flags)
		{
			if (this.BlockedEntities.Contains(source))
			{
				return true;
			}
			if (this.BlockedEntities.Contains(destination))
			{
				return true;
			}
			if ((source_flags & TransferFlags.AllowSourceDuplication) <= TransferFlags.Null)
			{
				this.BlockedEntities.Add(source);
			}
			this.BlockedEntities.Add(destination);
			return false;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400072C RID: 1836
		private EntityQuery Acceptances;

		// Token: 0x0400072D RID: 1837
		private HashSet<Entity> BlockedEntities = new HashSet<Entity>();

		// Token: 0x0400072E RID: 1838
		private Dictionary<SystemReference, IAcceptTransfers> AcceptTransfers = new Dictionary<SystemReference, IAcceptTransfers>();

		// Token: 0x0400072F RID: 1839
		private Dictionary<SystemReference, ISendTransfers> SendTransfers = new Dictionary<SystemReference, ISendTransfers>();

		// Token: 0x04000730 RID: 1840
		private List<ResolveTransfers.Acceptance> AcceptanceList = new List<ResolveTransfers.Acceptance>();

		// Token: 0x020002B0 RID: 688
		private struct Acceptance
		{
			// Token: 0x04000731 RID: 1841
			public Entity Entity;

			// Token: 0x04000732 RID: 1842
			public CItemTransferAccept Data;

			// Token: 0x04000733 RID: 1843
			public int Priority;

			// Token: 0x04000734 RID: 1844
			public bool IgnoreDuplication;
		}
	}
}
