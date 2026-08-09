using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000618 RID: 1560
	[UpdateInGroup(typeof(CreationGroup))]
	public class AttachKitchenItemProperties : GameSystemBase
	{
		// Token: 0x060011C3 RID: 4547 RVA: 0x0004D6A8 File Offset: 0x0004B8A8
		protected override void OnUpdate()
		{
			AttachKitchenItemProperties.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AttachKitchenItemProperties.<>c__DisplayClass0_0);
			EntityCommandBuffer commandBuffer = base.GetCommandBuffer(ECB.PostCreation);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, commandBuffer);
			CS$<>8__locals1.data = base.Data;
			ForEachLambdaJobDescription entities = base.Entities;
			AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0004D780 File Offset: 0x0004B980
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AttachKitchenItemProperties.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0004D7B8 File Offset: 0x0004B9B8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CCreateItem>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400119D RID: 4509
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400119E RID: 4510
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200061A RID: 1562
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060011C9 RID: 4553 RVA: 0x0004D830 File Offset: 0x0004BA30
			internal void OriginalLambdaBody(Entity e, in CCreateItem id)
			{
				Item item;
				if (!this.data.TryGet<Item>(id, out item, true))
				{
					return;
				}
				ItemHelpers.AddItemComponents(this.ctx, e, item);
			}

			// Token: 0x060011CA RID: 4554 RVA: 0x0004D866 File Offset: 0x0004BA66
			public void ReadFromDisplayClass(ref AttachKitchenItemProperties.<>c__DisplayClass0_0 displayClass)
			{
				this.data = displayClass.data;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x0004D880 File Offset: 0x0004BA80
			public void WriteToDisplayClass(ref AttachKitchenItemProperties.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.data = this.data;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060011CC RID: 4556 RVA: 0x0004D89C File Offset: 0x0004BA9C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x0004D8E0 File Offset: 0x0004BAE0
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_id.For(i));
				}
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x0004D944 File Offset: 0x0004BB44
			public void ScheduleTimeInitialize(AttachKitchenItemProperties componentSystem, ref AttachKitchenItemProperties.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060011CF RID: 4559 RVA: 0x0004D95C File Offset: 0x0004BB5C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040011A1 RID: 4513
			public GameData data;

			// Token: 0x040011A2 RID: 4514
			public EntityContext ctx;

			// Token: 0x040011A3 RID: 4515
			private AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040011A4 RID: 4516
			[NativeDisableUnsafePtrRestriction]
			private unsafe AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040011A5 RID: 4517
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200061B RID: 1563
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060011D0 RID: 4560 RVA: 0x0004D97D File Offset: 0x0004BB7D
				public void ScheduleTimeInitialize(AttachKitchenItemProperties componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_id.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060011D1 RID: 4561 RVA: 0x0004D99C File Offset: 0x0004BB9C
				public AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AttachKitchenItemProperties.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_id = this.forParameter_id.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040011A6 RID: 4518
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040011A7 RID: 4519
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCreateItem> forParameter_id;

				// Token: 0x0200061C RID: 1564
				public struct Runtimes
				{
					// Token: 0x040011A8 RID: 4520
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040011A9 RID: 4521
					public LambdaParameterValueProvider_IComponentData<CCreateItem>.Runtime runtime_id;
				}
			}
		}
	}
}
