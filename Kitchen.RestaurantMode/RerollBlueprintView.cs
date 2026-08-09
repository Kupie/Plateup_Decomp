using System;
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
	// Token: 0x0200021E RID: 542
	[Serializable]
	public class RerollBlueprintView : UpdatableObjectView<RerollBlueprintView.ViewData>
	{
		// Token: 0x06000684 RID: 1668 RVA: 0x00020ADC File Offset: 0x0001ECDC
		protected override void UpdateData(RerollBlueprintView.ViewData data)
		{
			string text = ((data.PlayerMoney >= data.Price) ? string.Format("<size=2.4>{0}</size><size=2><sprite name=\"coin\" color=#FF9800>", data.Price) : string.Format("<size=2.4>{0}</size><size=2><sprite name=\"coin\" color=#660700>", data.Price));
			this.Title.text = base.Localisation["LABEL_REROLL", new object[] { data.Price }] + "\n" + text;
		}

		// Token: 0x04000521 RID: 1313
		[Header("References")]
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x0200021F RID: 543
		public class UpdateRerollBlueprintView : IncrementalViewSystemBase<RerollBlueprintView.ViewData>
		{
			// Token: 0x06000686 RID: 1670 RVA: 0x00020B66 File Offset: 0x0001ED66
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CRerollShopAfterDuration) }));
			}

			// Token: 0x06000687 RID: 1671 RVA: 0x00020B98 File Offset: 0x0001ED98
			protected override void OnUpdate()
			{
				RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.money = base.GetOrDefault<SMoney>().Amount;
				CS$<>8__locals1.cost = base.GetOrDefault<SRerollCost>().Cost;
				ForEachLambdaJobDescription entities = base.Entities;
				RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000689 RID: 1673 RVA: 0x00020C70 File Offset: 0x0001EE70
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = RerollBlueprintView.UpdateRerollBlueprintView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600068A RID: 1674 RVA: 0x00020CA8 File Offset: 0x0001EEA8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CRerollShopAfterDuration>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000522 RID: 1314
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000523 RID: 1315
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000221 RID: 545
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600068D RID: 1677 RVA: 0x00020D30 File Offset: 0x0001EF30
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CRerollShopAfterDuration reroll)
				{
					this.<>4__this.SendUpdate(linked_view, new RerollBlueprintView.ViewData
					{
						PlayerMoney = this.money,
						Price = this.cost
					}, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x0600068E RID: 1678 RVA: 0x00020D78 File Offset: 0x0001EF78
				public void ReadFromDisplayClass(ref RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.money = displayClass.money;
					this.cost = displayClass.cost;
				}

				// Token: 0x0600068F RID: 1679 RVA: 0x00020D9E File Offset: 0x0001EF9E
				public void WriteToDisplayClass(ref RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.money = this.money;
					displayClass.cost = this.cost;
				}

				// Token: 0x06000690 RID: 1680 RVA: 0x00020DC4 File Offset: 0x0001EFC4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000691 RID: 1681 RVA: 0x00020E08 File Offset: 0x0001F008
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CRerollShopAfterDuration crerollShopAfterDuration = runtimes.runtime_reroll.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in crerollShopAfterDuration);
					}
				}

				// Token: 0x06000692 RID: 1682 RVA: 0x00020E92 File Offset: 0x0001F092
				public void ScheduleTimeInitialize(RerollBlueprintView.UpdateRerollBlueprintView componentSystem, ref RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000693 RID: 1683 RVA: 0x00020EAC File Offset: 0x0001F0AC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000527 RID: 1319
				public RerollBlueprintView.UpdateRerollBlueprintView <>4__this;

				// Token: 0x04000528 RID: 1320
				public int money;

				// Token: 0x04000529 RID: 1321
				public int cost;

				// Token: 0x0400052A RID: 1322
				private RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400052B RID: 1323
				[NativeDisableUnsafePtrRestriction]
				private unsafe RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400052C RID: 1324
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000222 RID: 546
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000694 RID: 1684 RVA: 0x00020ECD File Offset: 0x0001F0CD
					public void ScheduleTimeInitialize(RerollBlueprintView.UpdateRerollBlueprintView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_reroll.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000695 RID: 1685 RVA: 0x00020F04 File Offset: 0x0001F104
					public RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new RerollBlueprintView.UpdateRerollBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_reroll = this.forParameter_reroll.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400052D RID: 1325
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400052E RID: 1326
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400052F RID: 1327
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000530 RID: 1328
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration> forParameter_reroll;

					// Token: 0x02000223 RID: 547
					public struct Runtimes
					{
						// Token: 0x04000531 RID: 1329
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000532 RID: 1330
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000533 RID: 1331
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000534 RID: 1332
						public LambdaParameterValueProvider_IComponentData_Tag<CRerollShopAfterDuration>.Runtime runtime_reroll;
					}
				}
			}
		}

		// Token: 0x02000224 RID: 548
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<RerollBlueprintView.ViewData>
		{
			// Token: 0x06000696 RID: 1686 RVA: 0x00020F75 File Offset: 0x0001F175
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<RerollBlueprintView>(false);
			}

			// Token: 0x06000697 RID: 1687 RVA: 0x00020F7E File Offset: 0x0001F17E
			public bool IsChangedFrom(RerollBlueprintView.ViewData check)
			{
				return this.PlayerMoney != check.PlayerMoney || this.Price != check.Price;
			}

			// Token: 0x04000535 RID: 1333
			[Key(0)]
			public int Price;

			// Token: 0x04000536 RID: 1334
			[Key(1)]
			public int PlayerMoney;
		}
	}
}
