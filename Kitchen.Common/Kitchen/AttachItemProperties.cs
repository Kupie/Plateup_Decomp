using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000237 RID: 567
	[UpdateInGroup(typeof(CreationGroup))]
	public class AttachItemProperties : GenericSystemBase
	{
		// Token: 0x060006C9 RID: 1737 RVA: 0x0001C01A File Offset: 0x0001A21A
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCreateItem) }));
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001C04C File Offset: 0x0001A24C
		protected override void OnUpdate()
		{
			AttachItemProperties.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AttachItemProperties.<>c__DisplayClass1_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.PostCreation);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001C124 File Offset: 0x0001A324
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttachItemProperties.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001C15C File Offset: 0x0001A35C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCreateItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040005EB RID: 1515
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040005EC RID: 1516
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000239 RID: 569
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060006D0 RID: 1744 RVA: 0x0001C1D4 File Offset: 0x0001A3D4
			internal void OriginalLambdaBody(Entity e, in CCreateItem id)
			{
				Item item;
				if (!this.data.TryGet<Item>(id, out item, true))
				{
					return;
				}
				ItemProperties.Add(this.ctx, e, item);
			}

			// Token: 0x060006D1 RID: 1745 RVA: 0x0001C20A File Offset: 0x0001A40A
			public void ReadFromDisplayClass(ref AttachItemProperties.<>c__DisplayClass1_0 displayClass)
			{
				this.data = displayClass.data;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060006D2 RID: 1746 RVA: 0x0001C224 File Offset: 0x0001A424
			public void WriteToDisplayClass(ref AttachItemProperties.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.data = this.data;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060006D3 RID: 1747 RVA: 0x0001C240 File Offset: 0x0001A440
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060006D4 RID: 1748 RVA: 0x0001C284 File Offset: 0x0001A484
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_id.For(i));
				}
			}

			// Token: 0x060006D5 RID: 1749 RVA: 0x0001C2E8 File Offset: 0x0001A4E8
			public void ScheduleTimeInitialize(AttachItemProperties componentSystem, ref AttachItemProperties.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x0001C300 File Offset: 0x0001A500
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040005EF RID: 1519
			public GameData data;

			// Token: 0x040005F0 RID: 1520
			public EntityContext ctx;

			// Token: 0x040005F1 RID: 1521
			private AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040005F2 RID: 1522
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040005F3 RID: 1523
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200023A RID: 570
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006D7 RID: 1751 RVA: 0x0001C321 File Offset: 0x0001A521
				public void ScheduleTimeInitialize(AttachItemProperties componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060006D8 RID: 1752 RVA: 0x0001C340 File Offset: 0x0001A540
				public AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttachItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040005F4 RID: 1524
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040005F5 RID: 1525
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateItem> forParameter_id;

				// Token: 0x0200023B RID: 571
				public struct Runtimes
				{
					// Token: 0x040005F6 RID: 1526
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040005F7 RID: 1527
					public LambdaParameterValueProvider_IComponentData<CCreateItem>.Runtime runtime_id;
				}
			}
		}
	}
}
