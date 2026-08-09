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
	// Token: 0x0200025C RID: 604
	[Serializable]
	public class MoneyDisplayView : UpdatableObjectView<MoneyDisplayView.ViewData>
	{
		// Token: 0x06000739 RID: 1849 RVA: 0x00023A10 File Offset: 0x00021C10
		public override void Initialise()
		{
			base.Initialise();
			this.MoneyNumber.text = "0";
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00023A28 File Offset: 0x00021C28
		protected override void UpdateData(MoneyDisplayView.ViewData view_data)
		{
			ref MoneyDisplayView.ViewData data = this.Data;
			this.Data = view_data;
			if (data.Money != this.Data.Money)
			{
				this.MoneyNumber.text = string.Format("{0}", this.Data.Money);
			}
		}

		// Token: 0x040005C6 RID: 1478
		[SerializeField]
		[Header("References")]
		private TextMeshPro MoneyNumber;

		// Token: 0x040005C7 RID: 1479
		[Header("State")]
		private MoneyDisplayView.ViewData Data;

		// Token: 0x0200025D RID: 605
		public class UpdateMoneyDisplayView : IncrementalViewSystemBase<MoneyDisplayView.ViewData>
		{
			// Token: 0x0600073C RID: 1852 RVA: 0x00023A81 File Offset: 0x00021C81
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireSingletonForUpdate<SKitchenStatus>();
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x00023A90 File Offset: 0x00021C90
			protected override void OnUpdate()
			{
				MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.money = this._SingletonEntityQuery_SMoney_60.GetSingleton<SMoney>();
				ForEachLambdaJobDescription entities = base.Entities;
				MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x00023B64 File Offset: 0x00021D64
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = MoneyDisplayView.UpdateMoneyDisplayView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SMoney_60 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x00023BCC File Offset: 0x00021DCC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CMoneyDisplay>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040005C8 RID: 1480
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040005C9 RID: 1481
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x040005CA RID: 1482
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SMoney_60;

			// Token: 0x0200025F RID: 607
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000743 RID: 1859 RVA: 0x00023C54 File Offset: 0x00021E54
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view)
				{
					this.<>4__this.SendUpdate(linked_view, new MoneyDisplayView.ViewData
					{
						Money = this.money
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000744 RID: 1860 RVA: 0x00023C94 File Offset: 0x00021E94
				public void ReadFromDisplayClass(ref MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.money = displayClass.money;
				}

				// Token: 0x06000745 RID: 1861 RVA: 0x00023CAE File Offset: 0x00021EAE
				public void WriteToDisplayClass(ref MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.money = this.money;
				}

				// Token: 0x06000746 RID: 1862 RVA: 0x00023CC8 File Offset: 0x00021EC8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000747 RID: 1863 RVA: 0x00023D0C File Offset: 0x00021F0C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i));
					}
				}

				// Token: 0x06000748 RID: 1864 RVA: 0x00023D7F File Offset: 0x00021F7F
				public void ScheduleTimeInitialize(MoneyDisplayView.UpdateMoneyDisplayView componentSystem, ref MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000749 RID: 1865 RVA: 0x00023D98 File Offset: 0x00021F98
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040005CD RID: 1485
				public MoneyDisplayView.UpdateMoneyDisplayView <>4__this;

				// Token: 0x040005CE RID: 1486
				public SMoney money;

				// Token: 0x040005CF RID: 1487
				private MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040005D0 RID: 1488
				[NativeDisableUnsafePtrRestriction]
				private unsafe MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040005D1 RID: 1489
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000260 RID: 608
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600074A RID: 1866 RVA: 0x00023DB9 File Offset: 0x00021FB9
					public void ScheduleTimeInitialize(MoneyDisplayView.UpdateMoneyDisplayView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600074B RID: 1867 RVA: 0x00023DE4 File Offset: 0x00021FE4
					public MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new MoneyDisplayView.UpdateMoneyDisplayView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040005D2 RID: 1490
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040005D3 RID: 1491
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040005D4 RID: 1492
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x02000261 RID: 609
					public struct Runtimes
					{
						// Token: 0x040005D5 RID: 1493
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040005D6 RID: 1494
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040005D7 RID: 1495
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;
					}
				}
			}
		}

		// Token: 0x02000262 RID: 610
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<MoneyDisplayView.ViewData>
		{
			// Token: 0x0600074C RID: 1868 RVA: 0x00023E40 File Offset: 0x00022040
			public bool IsChangedFrom(MoneyDisplayView.ViewData check)
			{
				return this.Money != check.Money;
			}

			// Token: 0x040005D8 RID: 1496
			[Key(0)]
			public int Money;
		}
	}
}
