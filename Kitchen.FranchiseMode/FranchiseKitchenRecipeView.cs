using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class FranchiseKitchenRecipeView : UpdatableObjectView<FranchiseKitchenRecipeView.ViewData>
	{
		// Token: 0x060000ED RID: 237 RVA: 0x0000649C File Offset: 0x0000469C
		protected override void UpdateData(FranchiseKitchenRecipeView.ViewData data)
		{
			if (data.LocalisationKey != null)
			{
				string text = base.Localisation[data.LocalisationKey];
				base.gameObject.SetActive(true);
				this.Description.text = text;
			}
			else
			{
				Dish dish;
				if (!GameData.Main.TryGet<Dish>(data.Dish, out dish, false))
				{
					this.Description.text = "-";
					base.gameObject.SetActive(false);
					return;
				}
				base.gameObject.SetActive(true);
				this.Description.text = base.Localisation[dish.ID];
			}
			if (this.Animator != null)
			{
				this.Animator.Update(0f);
			}
		}

		// Token: 0x040000B9 RID: 185
		[SerializeField]
		[Header("References")]
		private TextMeshPro Description;

		// Token: 0x040000BA RID: 186
		[SerializeField]
		private Animator Animator;

		// Token: 0x0200004C RID: 76
		public class UpdateView : IncrementalViewSystemBase<FranchiseKitchenRecipeView.ViewData>
		{
			// Token: 0x060000EF RID: 239 RVA: 0x00006560 File Offset: 0x00004760
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				ForEachLambdaJobDescription entities2 = base.Entities;
				FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
			}

			// Token: 0x060000F3 RID: 243 RVA: 0x000066CC File Offset: 0x000048CC
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = FranchiseKitchenRecipeView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this.<>OnUpdate_LambdaJob1_entityQuery = FranchiseKitchenRecipeView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
				FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			}

			// Token: 0x060000F4 RID: 244 RVA: 0x0000673C File Offset: 0x0000493C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CFranchiseKitchenIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x000067B0 File Offset: 0x000049B0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CFranchiseTutorialIndicator>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040000BB RID: 187
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040000BC RID: 188
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x040000BD RID: 189
			private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

			// Token: 0x040000BE RID: 190
			private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

			// Token: 0x0200004D RID: 77
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060000F6 RID: 246 RVA: 0x00006823 File Offset: 0x00004A23
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CFranchiseKitchenIndicator info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x060000F7 RID: 247 RVA: 0x00006840 File Offset: 0x00004A40
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060000F8 RID: 248 RVA: 0x00006884 File Offset: 0x00004A84
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x060000F9 RID: 249 RVA: 0x00006906 File Offset: 0x00004B06
				public void ScheduleTimeInitialize(FranchiseKitchenRecipeView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060000FA RID: 250 RVA: 0x00006920 File Offset: 0x00004B20
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040000BF RID: 191
				public FranchiseKitchenRecipeView.UpdateView hostInstance;

				// Token: 0x040000C0 RID: 192
				private FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040000C1 RID: 193
				[NativeDisableUnsafePtrRestriction]
				private unsafe FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040000C2 RID: 194
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200004E RID: 78
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060000FB RID: 251 RVA: 0x00006941 File Offset: 0x00004B41
					public void ScheduleTimeInitialize(FranchiseKitchenRecipeView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060000FC RID: 252 RVA: 0x00006978 File Offset: 0x00004B78
					public FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040000C3 RID: 195
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040000C4 RID: 196
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040000C5 RID: 197
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040000C6 RID: 198
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CFranchiseKitchenIndicator> forParameter_info;

					// Token: 0x0200004F RID: 79
					public struct Runtimes
					{
						// Token: 0x040000C7 RID: 199
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040000C8 RID: 200
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040000C9 RID: 201
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040000CA RID: 202
						public LambdaParameterValueProvider_IComponentData<CFranchiseKitchenIndicator>.Runtime runtime_info;
					}
				}
			}

			// Token: 0x02000050 RID: 80
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
			{
				// Token: 0x060000FD RID: 253 RVA: 0x000069E9 File Offset: 0x00004BE9
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view, [In] ref CFranchiseTutorialIndicator info)
				{
					this.hostInstance.<OnUpdate>b__0_1(entity, entityInQueryIndex, in view, in info);
				}

				// Token: 0x060000FE RID: 254 RVA: 0x00006A08 File Offset: 0x00004C08
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060000FF RID: 255 RVA: 0x00006A4C File Offset: 0x00004C4C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x06000100 RID: 256 RVA: 0x00006ACE File Offset: 0x00004CCE
				public void ScheduleTimeInitialize(FranchiseKitchenRecipeView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000101 RID: 257 RVA: 0x00006AE8 File Offset: 0x00004CE8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040000CB RID: 203
				public FranchiseKitchenRecipeView.UpdateView hostInstance;

				// Token: 0x040000CC RID: 204
				private FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040000CD RID: 205
				[NativeDisableUnsafePtrRestriction]
				private unsafe FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040000CE RID: 206
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000051 RID: 81
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000102 RID: 258 RVA: 0x00006B09 File Offset: 0x00004D09
					public void ScheduleTimeInitialize(FranchiseKitchenRecipeView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000103 RID: 259 RVA: 0x00006B40 File Offset: 0x00004D40
					public FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new FranchiseKitchenRecipeView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040000CF RID: 207
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040000D0 RID: 208
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040000D1 RID: 209
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040000D2 RID: 210
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CFranchiseTutorialIndicator> forParameter_info;

					// Token: 0x02000052 RID: 82
					public struct Runtimes
					{
						// Token: 0x040000D3 RID: 211
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040000D4 RID: 212
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040000D5 RID: 213
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040000D6 RID: 214
						public LambdaParameterValueProvider_IComponentData<CFranchiseTutorialIndicator>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x02000053 RID: 83
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<FranchiseKitchenRecipeView.ViewData>
		{
			// Token: 0x06000104 RID: 260 RVA: 0x00006BB1 File Offset: 0x00004DB1
			public bool IsChangedFrom(FranchiseKitchenRecipeView.ViewData check)
			{
				return this.Dish != check.Dish || this.LocalisationKey != check.LocalisationKey;
			}

			// Token: 0x040000D7 RID: 215
			[Key(0)]
			public int Dish;

			// Token: 0x040000D8 RID: 216
			[Key(1)]
			public string LocalisationKey;
		}
	}
}
