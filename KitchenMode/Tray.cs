using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000665 RID: 1637
	public class Tray : GameSystemBase
	{
		// Token: 0x060012CC RID: 4812 RVA: 0x000511F6 File Offset: 0x0004F3F6
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CToolStorage) }));
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00051228 File Offset: 0x0004F428
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			Tray.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(Tray.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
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
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000512E3 File Offset: 0x0004F4E3
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = Tray.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00051308 File Offset: 0x0004F508
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CToolStorage>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CItemStorage>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001281 RID: 4737
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001282 RID: 4738
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000666 RID: 1638
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060012D2 RID: 4818 RVA: 0x0005138E File Offset: 0x0004F58E
			public void OriginalLambdaBody(Entity e, [In] ref CToolStorage storage_tool)
			{
				this.hostInstance.<OnUpdate>b__1_0(e, in storage_tool);
			}

			// Token: 0x060012D4 RID: 4820 RVA: 0x000513B8 File Offset: 0x0004F5B8
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CToolStorage ctoolStorage2;
				CToolStorage ctoolStorage = ptr.runtime_storage_tool.For(entity, out ctoolStorage2);
				UnsafeUtility.AsRef<Tray.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref ctoolStorage);
			}

			// Token: 0x060012D5 RID: 4821 RVA: 0x00051414 File Offset: 0x0004F614
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, Tray.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060012D6 RID: 4822 RVA: 0x0005145D File Offset: 0x0004F65D
			public void ScheduleTimeInitialize(Tray componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04001283 RID: 4739
			public Tray hostInstance;

			// Token: 0x04001284 RID: 4740
			private Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001285 RID: 4741
			[NativeDisableUnsafePtrRestriction]
			private unsafe Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001286 RID: 4742
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000667 RID: 1639
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060012D7 RID: 4823 RVA: 0x00051466 File Offset: 0x0004F666
				public void ScheduleTimeInitialize(Tray componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_storage_tool.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060012D8 RID: 4824 RVA: 0x00051484 File Offset: 0x0004F684
				public Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(Tray.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_storage_tool = this.forParameter_storage_tool.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04001287 RID: 4743
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001288 RID: 4744
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CToolStorage> forParameter_storage_tool;

				// Token: 0x02000668 RID: 1640
				public struct Runtimes
				{
					// Token: 0x04001289 RID: 4745
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400128A RID: 4746
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400128B RID: 4747
					public LambdaParameterValueProvider_IComponentData<CToolStorage>.StructuralChangeRuntime runtime_storage_tool;
				}
			}
		}
	}
}
