using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.NetworkSupport;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000402 RID: 1026
	public class InfoManagerUpdateView : ResponsiveViewSystemBase<InfoManagerViewData, InfoManagerResponseData>
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x000338BC File Offset: 0x00031ABC
		protected override void Initialise()
		{
			base.Initialise();
			this.PlayerEntities = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPlayer),
				typeof(CPlayerColour)
			});
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00033910 File Offset: 0x00031B10
		protected override void OnUpdate()
		{
			InfoManagerUpdateView.<>c__DisplayClass7_0 CS$<>8__locals1 = default(InfoManagerUpdateView.<>c__DisplayClass7_0);
			CS$<>8__locals1.<>4__this = this;
			this.EnsureSingleton();
			using (NativeArray<Entity> nativeArray = this.PlayerEntities.ToEntityArray(Allocator.TempJob))
			{
				if (this.UpdateInfo(nativeArray))
				{
					this.LinkedViewCache.Clear();
				}
				CS$<>8__locals1.cache_updated = false;
				ForEachLambdaJobDescription entities = base.Entities;
				InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00033A20 File Offset: 0x00031C20
		protected bool UpdateInfo(NativeArray<Entity> user_entities)
		{
			this._TempPlayerCache.Clear();
			this._TempPeerCache.Clear();
			foreach (Entity entity in user_entities)
			{
				this._TempPlayerCache.Add(this.PlayerInfoFromEntity(entity));
			}
			List<NetworkTargetDescription> list = new List<NetworkTargetDescription>();
			Session.GetConnectedPlayers(ref list);
			this._TempPeerCache.Add(new InfoManagerPeerDetail
			{
				Identifier = InputSourceIdentifier.Identifier,
				MainName = Platform.Current.GetDisplayName(Platform.Current.PrimaryUser)
			});
			foreach (NetworkTargetDescription networkTargetDescription in list)
			{
				this._TempPeerCache.Add(this.PeerInfoFromDescription(networkTargetDescription));
			}
			for (int i = 0; i < this._TempPeerCache.Count; i++)
			{
				InfoManagerPeerDetail infoManagerPeerDetail = this._TempPeerCache[i];
				using (List<InfoManagerPlayerDetail>.Enumerator enumerator3 = this._TempPlayerCache.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.Identifier == infoManagerPeerDetail.Identifier)
						{
							infoManagerPeerDetail.HasPlayers = true;
							this._TempPeerCache[i] = infoManagerPeerDetail;
							break;
						}
					}
				}
			}
			bool flag = this.HasChangesInCache();
			List<InfoManagerPlayerDetail> playerInfoCache = this.PlayerInfoCache;
			List<InfoManagerPlayerDetail> tempPlayerCache = this._TempPlayerCache;
			this._TempPlayerCache = playerInfoCache;
			this.PlayerInfoCache = tempPlayerCache;
			List<InfoManagerPeerDetail> peerInfoCache = this.PeerInfoCache;
			List<InfoManagerPeerDetail> tempPeerCache = this._TempPeerCache;
			this._TempPeerCache = peerInfoCache;
			this.PeerInfoCache = tempPeerCache;
			return flag;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00033BFC File Offset: 0x00031DFC
		private bool HasChangesInCache()
		{
			if (this._TempPeerCache.Count != this.PeerInfoCache.Count)
			{
				return true;
			}
			if (this._TempPlayerCache.Count != this.PlayerInfoCache.Count)
			{
				return true;
			}
			foreach (InfoManagerPeerDetail infoManagerPeerDetail in this._TempPeerCache)
			{
				bool flag = false;
				foreach (InfoManagerPeerDetail infoManagerPeerDetail2 in this.PeerInfoCache)
				{
					if (!infoManagerPeerDetail2.IsChangedFrom(infoManagerPeerDetail))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return true;
				}
			}
			foreach (InfoManagerPlayerDetail infoManagerPlayerDetail in this._TempPlayerCache)
			{
				bool flag2 = false;
				foreach (InfoManagerPlayerDetail infoManagerPlayerDetail2 in this.PlayerInfoCache)
				{
					if (!infoManagerPlayerDetail2.IsChangedFrom(infoManagerPlayerDetail))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00033D70 File Offset: 0x00031F70
		private InfoManagerPeerDetail PeerInfoFromDescription(NetworkTargetDescription description)
		{
			ValueTuple<SourceIdentifier, NetworkPeerInformation> valueTuple;
			if (Session.GetPeerInfo(description.Target, out valueTuple))
			{
				return new InfoManagerPeerDetail
				{
					Identifier = valueTuple.Item1,
					MainName = valueTuple.Item2.Name
				};
			}
			return default(InfoManagerPeerDetail);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00033DC0 File Offset: 0x00031FC0
		private InfoManagerPlayerDetail PlayerInfoFromEntity(Entity user)
		{
			CPlayer component = base.GetComponent<CPlayer>(user);
			string text = PlatformSettings.MissingUserName;
			NetworkPeerInformation networkPeerInformation;
			if (component.InputSource == InputSourceIdentifier.Identifier)
			{
				PlatformUser platformUser = Session.GameCreator.InputSource.GetPlatformUser(component.ID);
				text = Platform.Current.GetDisplayName(platformUser);
			}
			else if (Session.GetPeerInfo(component.InputSource, out networkPeerInformation))
			{
				text = networkPeerInformation.Name;
			}
			string text2;
			this.PlayerNameCache.TryGetValue(component.ID, out text2);
			text2 = (string.IsNullOrEmpty(text2) ? text : text2);
			CJoiningPlayer cjoiningPlayer;
			CPlayerCosmetics cplayerCosmetics;
			return new InfoManagerPlayerDetail
			{
				ID = component.ID,
				Identifier = component.InputSource,
				MainName = text,
				SubName = text2,
				Index = component.Index,
				JoinProgress = (base.Require<CJoiningPlayer>(user, out cjoiningPlayer) ? cjoiningPlayer.Progress : (-1f)),
				Colour = base.GetComponent<CPlayerColour>(user).Color,
				Cosmetics = (base.Require<CPlayerCosmetics>(user, out cplayerCosmetics) ? cplayerCosmetics.Cosmetics : default(DataObjectList))
			};
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00033EF4 File Offset: 0x000320F4
		private void HandleResponse(InfoManagerResponseData responses)
		{
			foreach (InfoManagerResponseUpdate infoManagerResponseUpdate in responses.Updates)
			{
				this.PlayerNameCache[infoManagerResponseUpdate.PlayerID] = infoManagerResponseUpdate.Profile.Name;
				if (infoManagerResponseUpdate.Profile.Colour != default(Color))
				{
					Entity entity = base.EntityManager.CreateEntity();
					base.EntityManager.AddComponentData<CSetPlayerProfile>(entity, new CSetPlayerProfile
					{
						PlayerID = infoManagerResponseUpdate.PlayerID,
						Colour = infoManagerResponseUpdate.Profile.Colour,
						Cosmetics = infoManagerResponseUpdate.Profile.Cosmetics
					});
				}
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00033FDC File Offset: 0x000321DC
		private void EnsureSingleton()
		{
			if (!base.HasSingleton<SPlayerInfoManager>())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SPlayerInfoManager),
					typeof(CRequiresView),
					typeof(CPosition),
					typeof(CPersistThroughSceneChanges)
				});
				base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
				{
					Type = ViewType.PlayerInfoManager,
					ViewMode = ViewMode.Screen
				});
				base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0f, 0f)));
			}
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00034130 File Offset: 0x00032330
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InfoManagerUpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00034154 File Offset: 0x00032354
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CLinkedView>(),
				ComponentType.ReadOnly<SPlayerInfoManager>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A87 RID: 2695
		private EntityQuery PlayerEntities;

		// Token: 0x04000A88 RID: 2696
		private List<InfoManagerPlayerDetail> PlayerInfoCache = new List<InfoManagerPlayerDetail>();

		// Token: 0x04000A89 RID: 2697
		private List<InfoManagerPeerDetail> PeerInfoCache = new List<InfoManagerPeerDetail>();

		// Token: 0x04000A8A RID: 2698
		private List<int> LinkedViewCache = new List<int>();

		// Token: 0x04000A8B RID: 2699
		private InfoManagerViewData _TransmitCache = new InfoManagerViewData
		{
			Players = new List<InfoManagerPlayerDetail>(),
			Peers = new List<InfoManagerPeerDetail>()
		};

		// Token: 0x04000A8C RID: 2700
		private Dictionary<int, string> PlayerNameCache = new Dictionary<int, string>();

		// Token: 0x04000A8D RID: 2701
		private List<InfoManagerPlayerDetail> _TempPlayerCache = new List<InfoManagerPlayerDetail>();

		// Token: 0x04000A8E RID: 2702
		private List<InfoManagerPeerDetail> _TempPeerCache = new List<InfoManagerPeerDetail>();

		// Token: 0x04000A8F RID: 2703
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A90 RID: 2704
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000404 RID: 1028
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000B87 RID: 2951 RVA: 0x000341DC File Offset: 0x000323DC
			internal void OriginalLambdaBody(Entity entity, in CLinkedView linked_view, in SPlayerInfoManager man)
			{
				if (!this.<>4__this.LinkedViewCache.Contains(linked_view.Identifier.Identifier))
				{
					this.<>4__this.LinkedViewCache.Add(linked_view.Identifier.Identifier);
					if (!this.cache_updated)
					{
						this.cache_updated = true;
						this.<>4__this._TransmitCache.Players.Clear();
						this.<>4__this._TransmitCache.Peers.Clear();
						foreach (InfoManagerPeerDetail infoManagerPeerDetail in this.<>4__this.PeerInfoCache)
						{
							this.<>4__this._TransmitCache.Peers.Add(infoManagerPeerDetail);
						}
						foreach (InfoManagerPlayerDetail infoManagerPlayerDetail in this.<>4__this.PlayerInfoCache)
						{
							this.<>4__this._TransmitCache.Players.Add(infoManagerPlayerDetail);
						}
					}
					this.<>4__this.SendUpdate(linked_view, this.<>4__this._TransmitCache, MessageType.ViewUpdate, 0);
				}
				this.<>4__this.ApplyUpdates(linked_view.Identifier, new Action<InfoManagerResponseData>(this.<>4__this.HandleResponse), false);
			}

			// Token: 0x06000B88 RID: 2952 RVA: 0x00034358 File Offset: 0x00032558
			public void ReadFromDisplayClass(ref InfoManagerUpdateView.<>c__DisplayClass7_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.cache_updated = displayClass.cache_updated;
			}

			// Token: 0x06000B89 RID: 2953 RVA: 0x00034372 File Offset: 0x00032572
			public void WriteToDisplayClass(ref InfoManagerUpdateView.<>c__DisplayClass7_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.cache_updated = this.cache_updated;
			}

			// Token: 0x06000B8B RID: 2955 RVA: 0x000343A0 File Offset: 0x000325A0
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_entity.For(entity);
				CLinkedView clinkedView2;
				CLinkedView clinkedView = ptr.runtime_linked_view.For(entity, out clinkedView2);
				SPlayerInfoManager splayerInfoManager2;
				SPlayerInfoManager splayerInfoManager = ptr.runtime_man.For(entity, out splayerInfoManager2);
				UnsafeUtility.AsRef<InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in clinkedView, in splayerInfoManager);
			}

			// Token: 0x06000B8C RID: 2956 RVA: 0x00034418 File Offset: 0x00032618
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000B8D RID: 2957 RVA: 0x00034461 File Offset: 0x00032661
			public void ScheduleTimeInitialize(InfoManagerUpdateView componentSystem, ref InfoManagerUpdateView.<>c__DisplayClass7_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04000A93 RID: 2707
			public InfoManagerUpdateView <>4__this;

			// Token: 0x04000A94 RID: 2708
			public bool cache_updated;

			// Token: 0x04000A95 RID: 2709
			private InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A96 RID: 2710
			[NativeDisableUnsafePtrRestriction]
			private unsafe InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A97 RID: 2711
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000405 RID: 1029
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B8E RID: 2958 RVA: 0x0003446A File Offset: 0x0003266A
				public void ScheduleTimeInitialize(InfoManagerUpdateView componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_man.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B8F RID: 2959 RVA: 0x00034494 File Offset: 0x00032694
				public InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InfoManagerUpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_entity = this.forParameter_entity.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_man = this.forParameter_man.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000A98 RID: 2712
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000A99 RID: 2713
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

				// Token: 0x04000A9A RID: 2714
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<SPlayerInfoManager> forParameter_man;

				// Token: 0x02000406 RID: 1030
				public struct Runtimes
				{
					// Token: 0x04000A9B RID: 2715
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000A9C RID: 2716
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_entity;

					// Token: 0x04000A9D RID: 2717
					public LambdaParameterValueProvider_IComponentData<CLinkedView>.StructuralChangeRuntime runtime_linked_view;

					// Token: 0x04000A9E RID: 2718
					public LambdaParameterValueProvider_IComponentData_Tag<SPlayerInfoManager>.StructuralChangeRuntime runtime_man;
				}
			}
		}
	}
}
