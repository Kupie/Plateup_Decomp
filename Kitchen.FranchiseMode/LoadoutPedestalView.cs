using System;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000169 RID: 361
	public class LoadoutPedestalView : UpdatableObjectView<LoadoutPedestalView.ViewData>
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x00017D12 File Offset: 0x00015F12
		protected override void UpdateData(LoadoutPedestalView.ViewData data)
		{
			this.Disabled.SetActive(data.IsDisabled);
		}

		// Token: 0x040003F4 RID: 1012
		[SerializeField]
		[Header("References")]
		private GameObject Disabled;

		// Token: 0x040003F5 RID: 1013
		[Header("State")]
		private LoadoutPedestalView.ViewData Data;

		// Token: 0x0200016A RID: 362
		public class UpdateView : IncrementalViewSystemBase<LoadoutPedestalView.ViewData>
		{
			// Token: 0x06000412 RID: 1042 RVA: 0x00017D30 File Offset: 0x00015F30
			protected override void OnUpdate()
			{
				LoadoutPedestalView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(LoadoutPedestalView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				Preferences.TryGet<bool>(Pref.SpeedrunMode, out CS$<>8__locals1.is_speedrun_mode);
				ForEachLambdaJobDescription entities = base.Entities;
				LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000414 RID: 1044 RVA: 0x00017DF0 File Offset: 0x00015FF0
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = LoadoutPedestalView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x00017E28 File Offset: 0x00016028
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CItemPedestal>(),
					ComponentType.ReadWrite<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040003F6 RID: 1014
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040003F7 RID: 1015
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200016C RID: 364
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000418 RID: 1048 RVA: 0x00017EB0 File Offset: 0x000160B0
				internal void OriginalLambdaBody(Entity entity, ref CLinkedView linked)
				{
					CSpeedrun cspeedrun;
					bool componentOfSingletonHolder = this.<>4__this.GetComponentOfSingletonHolder<CSpeedrun, SSelectedLayoutPedestal>(out cspeedrun);
					this.<>4__this.SendUpdate(linked, new LoadoutPedestalView.ViewData
					{
						IsDisabled = (componentOfSingletonHolder | this.is_speedrun_mode)
					}, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x06000419 RID: 1049 RVA: 0x00017EFB File Offset: 0x000160FB
				public void ReadFromDisplayClass(ref LoadoutPedestalView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.is_speedrun_mode = displayClass.is_speedrun_mode;
				}

				// Token: 0x0600041A RID: 1050 RVA: 0x00017F15 File Offset: 0x00016115
				public void WriteToDisplayClass(ref LoadoutPedestalView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.is_speedrun_mode = this.is_speedrun_mode;
				}

				// Token: 0x0600041B RID: 1051 RVA: 0x00017F30 File Offset: 0x00016130
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600041C RID: 1052 RVA: 0x00017F74 File Offset: 0x00016174
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_linked.For(i));
					}
				}

				// Token: 0x0600041D RID: 1053 RVA: 0x00017FD8 File Offset: 0x000161D8
				public void ScheduleTimeInitialize(LoadoutPedestalView.UpdateView componentSystem, ref LoadoutPedestalView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600041E RID: 1054 RVA: 0x00017FF0 File Offset: 0x000161F0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040003FA RID: 1018
				public LoadoutPedestalView.UpdateView <>4__this;

				// Token: 0x040003FB RID: 1019
				public bool is_speedrun_mode;

				// Token: 0x040003FC RID: 1020
				private LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040003FD RID: 1021
				[NativeDisableUnsafePtrRestriction]
				private unsafe LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040003FE RID: 1022
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200016D RID: 365
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600041F RID: 1055 RVA: 0x00018011 File Offset: 0x00016211
					public void ScheduleTimeInitialize(LoadoutPedestalView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked.ScheduleTimeInitialize(componentSystem, false);
					}

					// Token: 0x06000420 RID: 1056 RVA: 0x00018030 File Offset: 0x00016230
					public LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new LoadoutPedestalView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_linked = this.forParameter_linked.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003FF RID: 1023
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000400 RID: 1024
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked;

					// Token: 0x0200016E RID: 366
					public struct Runtimes
					{
						// Token: 0x04000401 RID: 1025
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000402 RID: 1026
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked;
					}
				}
			}
		}

		// Token: 0x0200016F RID: 367
		[MessagePackObject(false)]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<LoadoutPedestalView.ViewData>
		{
			// Token: 0x06000421 RID: 1057 RVA: 0x00018075 File Offset: 0x00016275
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<LoadoutPedestalView>(false);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x0001807E File Offset: 0x0001627E
			public bool IsChangedFrom(LoadoutPedestalView.ViewData check)
			{
				return this.IsDisabled != check.IsDisabled;
			}

			// Token: 0x04000403 RID: 1027
			[Key(1)]
			public bool IsDisabled;
		}
	}
}
