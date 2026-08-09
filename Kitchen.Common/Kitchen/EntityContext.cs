using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004C8 RID: 1224
	public struct EntityContext : IDisposable
	{
		// Token: 0x06000DFB RID: 3579 RVA: 0x0003C870 File Offset: 0x0003AA70
		public EntityContext(EntityManager manager)
		{
			this.Mode = EntityContext.EntityContextMode.EntityManager;
			this.Manager = manager;
			this.ECB = default(EntityCommandBuffer);
			this.ECBPW = default(EntityCommandBuffer.ParallelWriter);
			this.SortKey = 0;
			this.PlaybackOnDispose = false;
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0003C8A6 File Offset: 0x0003AAA6
		public EntityContext(EntityManager manager, EntityCommandBuffer ecb)
		{
			this.Mode = EntityContext.EntityContextMode.EntityCommandBuffer;
			this.Manager = manager;
			this.ECB = ecb;
			this.ECBPW = default(EntityCommandBuffer.ParallelWriter);
			this.SortKey = 0;
			this.PlaybackOnDispose = false;
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0003C8D7 File Offset: 0x0003AAD7
		public EntityContext(EntityManager manager, EntityCommandBuffer.ParallelWriter ecbpw, int index)
		{
			this.Mode = EntityContext.EntityContextMode.Parallel;
			this.Manager = manager;
			this.ECB = default(EntityCommandBuffer);
			this.ECBPW = ecbpw;
			this.SortKey = index;
			this.PlaybackOnDispose = false;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0003C908 File Offset: 0x0003AB08
		public EntityContext(EntityManager manager, EntityCommandBufferSystem system)
		{
			this.Mode = EntityContext.EntityContextMode.EntityCommandBuffer;
			this.Manager = manager;
			this.ECB = system.CreateCommandBuffer();
			this.ECBPW = default(EntityCommandBuffer.ParallelWriter);
			this.SortKey = 0;
			this.PlaybackOnDispose = false;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0003C940 File Offset: 0x0003AB40
		public static EntityContext WithTemporaryBuffer(EntityManager manager)
		{
			return new EntityContext(manager, new EntityCommandBuffer(Allocator.Temp))
			{
				PlaybackOnDispose = true
			};
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0003C964 File Offset: 0x0003AB64
		public bool IsValid
		{
			get
			{
				bool flag;
				try
				{
					flag = this.Manager.World.IsCreated;
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0003C99C File Offset: 0x0003AB9C
		public Entity CreateEntity()
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				return this.Manager.CreateEntity();
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				return this.ECB.CreateEntity();
			case EntityContext.EntityContextMode.Parallel:
				return this.ECBPW.CreateEntity(this.SortKey);
			default:
				return default(Entity);
			}
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0003C9F8 File Offset: 0x0003ABF8
		public Entity CreateEntity(EntityArchetype archetype)
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				return this.Manager.CreateEntity(archetype);
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				return this.ECB.CreateEntity(archetype);
			case EntityContext.EntityContextMode.Parallel:
				return this.ECBPW.CreateEntity(this.SortKey, archetype);
			default:
				return default(Entity);
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0003CA58 File Offset: 0x0003AC58
		public void Remove<T>(Entity entity) where T : struct, IComponentData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.RemoveComponent<T>(entity);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.RemoveComponent<T>(entity);
				return;
			case EntityContext.EntityContextMode.Parallel:
				this.ECBPW.RemoveComponent<T>(this.SortKey, entity);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0003CAAC File Offset: 0x0003ACAC
		public void Remove<T>(EntityQuery query) where T : struct, IComponentData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.RemoveComponent<T>(query);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.RemoveComponent<T>(query);
				return;
			case EntityContext.EntityContextMode.Parallel:
			{
				Debug.Log("Using a RemoveComponent(EntityQuery) on a PW");
				NativeArray<Entity> nativeArray = query.ToEntityArray(Allocator.TempJob);
				int length = nativeArray.Length;
				for (int i = 0; i < length; i++)
				{
					this.ECBPW.RemoveComponent<T>(this.SortKey, nativeArray[i]);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003CB30 File Offset: 0x0003AD30
		public void Add<T>(Entity entity) where T : struct, IComponentData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.AddComponent<T>(entity);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.AddComponent<T>(entity);
				return;
			case EntityContext.EntityContextMode.Parallel:
				this.ECBPW.AddComponent<T>(this.SortKey, entity);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0003CB84 File Offset: 0x0003AD84
		public void Add<T>(EntityQuery query) where T : struct, IComponentData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.AddComponent<T>(query);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.AddComponent<T>(query);
				return;
			case EntityContext.EntityContextMode.Parallel:
			{
				Debug.Log("Using a AddComponent(EntityQuery) on a PW");
				NativeArray<Entity> nativeArray = query.ToEntityArray(Allocator.TempJob);
				int length = nativeArray.Length;
				for (int i = 0; i < length; i++)
				{
					this.ECBPW.AddComponent<T>(this.SortKey, nativeArray[i]);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0003CC05 File Offset: 0x0003AE05
		public void Ensure<T>(Entity entity, bool should_exist = true) where T : struct, IComponentData
		{
			if (should_exist)
			{
				if (!this.Has<T>(entity))
				{
					this.Add<T>(entity);
					return;
				}
			}
			else if (this.Has<T>(entity))
			{
				this.Remove<T>(entity);
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0003CC2C File Offset: 0x0003AE2C
		public void Ensure<T>(T data, bool should_exist = true) where T : struct, IComponentData
		{
			Entity entity;
			bool flag = this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>().TryGetSingletonEntity<T>(out entity);
			if (should_exist)
			{
				if (!flag)
				{
					Entity entity2 = this.Manager.CreateEntity();
					this.Manager.AddComponent<T>(entity2);
				}
				this.Set<T>(data);
				return;
			}
			if (flag)
			{
				this.Destroy(entity);
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0003CC82 File Offset: 0x0003AE82
		public T Get<T>() where T : struct, IComponentData
		{
			return this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>().GetSingleton<T>();
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003CC99 File Offset: 0x0003AE99
		public Entity GetEntity<T>() where T : struct, IComponentData
		{
			return this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>().GetSingletonEntity<T>();
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003CCB0 File Offset: 0x0003AEB0
		public void Set<T>(T data) where T : struct, IComponentData
		{
			EntityContextUtilitySystem orCreateSystem = this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>();
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				orCreateSystem.SetSingleton<T>(data);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
			case EntityContext.EntityContextMode.Parallel:
			{
				Entity singletonEntity = orCreateSystem.GetSingletonEntity<T>();
				this.Set<T>(singletonEntity, data);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0003CD00 File Offset: 0x0003AF00
		public void Set<T>(Entity entity, T data) where T : struct, IComponentData
		{
			if (entity == default(Entity))
			{
				return;
			}
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				if (entity.Index >= 0)
				{
					this.Ensure<T>(entity, true);
				}
				if (TypeManager.GetTypeInfo(TypeManager.GetTypeIndex<T>()).IsZeroSized)
				{
					this.Manager.AddComponent(entity, typeof(T));
					return;
				}
				this.Manager.SetComponentData<T>(entity, data);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.AddComponent<T>(entity, data);
				return;
			case EntityContext.EntityContextMode.Parallel:
				this.ECBPW.AddComponent<T>(this.SortKey, entity, data);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003CDA8 File Offset: 0x0003AFA8
		public DynamicBuffer<T> ClearBuffer<T>(Entity entity) where T : struct, IBufferElementData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
			{
				DynamicBuffer<T> buffer = this.Manager.GetBuffer<T>(entity);
				buffer.Clear();
				return buffer;
			}
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				return this.ECB.SetBuffer<T>(entity);
			case EntityContext.EntityContextMode.Parallel:
				return this.ECBPW.SetBuffer<T>(this.SortKey, entity);
			default:
				return default(DynamicBuffer<T>);
			}
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0003CE10 File Offset: 0x0003B010
		public DynamicBuffer<T> AddBuffer<T>(Entity entity) where T : struct, IBufferElementData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				return this.Manager.AddBuffer<T>(entity);
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				return this.ECB.AddBuffer<T>(entity);
			case EntityContext.EntityContextMode.Parallel:
				return this.ECBPW.AddBuffer<T>(this.SortKey, entity);
			default:
				return default(DynamicBuffer<T>);
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0003CE70 File Offset: 0x0003B070
		public void AppendToBuffer<T>(Entity entity, T elem) where T : struct, IBufferElementData
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.GetBuffer<T>(entity).Add(elem);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.AppendToBuffer<T>(entity, elem);
				return;
			case EntityContext.EntityContextMode.Parallel:
				this.ECBPW.AppendToBuffer<T>(this.SortKey, entity, elem);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0003CED0 File Offset: 0x0003B0D0
		public void Destroy(Entity entity)
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				this.Manager.DestroyEntity(entity);
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.DestroyEntity(entity);
				return;
			case EntityContext.EntityContextMode.Parallel:
				this.ECBPW.DestroyEntity(this.SortKey, entity);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0003CF24 File Offset: 0x0003B124
		public void Destroy<T>() where T : struct, IComponentData
		{
			Entity entity;
			if (!this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>().TryGetSingletonEntity<T>(out entity))
			{
				return;
			}
			this.Destroy(entity);
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0003CF52 File Offset: 0x0003B152
		public DynamicBuffer<T> GetBuffer<T>(Entity entity) where T : struct, IBufferElementData
		{
			return this.Manager.GetBuffer<T>(entity);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0003CF60 File Offset: 0x0003B160
		public TOut[] GetBufferAs<TBuf, TOut>(Entity entity, Func<TBuf, TOut> map) where TBuf : struct, IBufferElementData
		{
			DynamicBuffer<TBuf> buffer = this.Manager.GetBuffer<TBuf>(entity);
			TOut[] array = new TOut[buffer.Length];
			for (int i = 0; i < buffer.Length; i++)
			{
				array[i] = map(buffer[i]);
			}
			return array;
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0003CFAF File Offset: 0x0003B1AF
		public T Get<T>(Entity entity) where T : struct, IComponentData
		{
			return this.Manager.GetComponentData<T>(entity);
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0003CFC0 File Offset: 0x0003B1C0
		public T GetOrDefault<T>(Entity entity) where T : struct, IComponentData
		{
			if (!this.Manager.HasComponent<T>(entity))
			{
				return default(T);
			}
			return this.Manager.GetComponentData<T>(entity);
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0003CFF1 File Offset: 0x0003B1F1
		public bool Has<T>(Entity entity) where T : struct, IComponentData
		{
			return this.Manager.HasComponent<T>(entity);
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0003CFFF File Offset: 0x0003B1FF
		public bool Has<T>() where T : struct, IComponentData
		{
			return this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>().HasSingleton<T>();
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0003D018 File Offset: 0x0003B218
		public bool Require<T>(out T comp) where T : struct, IComponentData
		{
			EntityContextUtilitySystem orCreateSystem = this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>();
			if (orCreateSystem.HasSingleton<T>())
			{
				comp = orCreateSystem.GetSingleton<T>();
				return true;
			}
			comp = default(T);
			return false;
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0003D054 File Offset: 0x0003B254
		public bool RequireEntity<T>(out Entity comp) where T : struct, IComponentData
		{
			EntityContextUtilitySystem orCreateSystem = this.Manager.World.GetOrCreateSystem<EntityContextUtilitySystem>();
			if (orCreateSystem.HasSingleton<T>())
			{
				comp = orCreateSystem.GetSingletonEntity<T>();
				return true;
			}
			comp = default(Entity);
			return false;
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0003D090 File Offset: 0x0003B290
		public bool Require<T>(Entity entity, out T comp) where T : struct, IComponentData
		{
			if (entity.Index < 0)
			{
				comp = default(T);
				return false;
			}
			if (!this.Manager.HasComponent<T>(entity))
			{
				comp = default(T);
				return false;
			}
			if (TypeManager.GetTypeInfo(TypeManager.GetTypeIndex<T>()).IsZeroSized)
			{
				comp = default(T);
				return true;
			}
			comp = this.Get<T>(entity);
			return true;
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0003D0EE File Offset: 0x0003B2EE
		public bool RequireBuffer<T>(Entity entity, out DynamicBuffer<T> comp) where T : struct, IBufferElementData
		{
			if (entity.Index < 0)
			{
				comp = default(DynamicBuffer<T>);
				return false;
			}
			if (this.Manager.HasComponent<T>(entity))
			{
				comp = this.GetBuffer<T>(entity);
				return true;
			}
			comp = default(DynamicBuffer<T>);
			return false;
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0003D128 File Offset: 0x0003B328
		public void TransferOrDefault<T>(Entity source, Entity dest) where T : struct, IComponentData
		{
			T t;
			this.Require<T>(source, out t);
			this.Set<T>(dest, t);
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0003D148 File Offset: 0x0003B348
		public void TransferOrSkip<T>(Entity source, Entity dest) where T : struct, IComponentData
		{
			T t;
			if (this.Require<T>(source, out t))
			{
				this.Set<T>(dest, t);
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0003D168 File Offset: 0x0003B368
		public void Playback()
		{
			switch (this.Mode)
			{
			case EntityContext.EntityContextMode.EntityManager:
				return;
			case EntityContext.EntityContextMode.EntityCommandBuffer:
				this.ECB.Playback(this.Manager);
				return;
			case EntityContext.EntityContextMode.Parallel:
				throw new ArgumentException("Can't playback a parallel ECB");
			default:
				return;
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0003D1AC File Offset: 0x0003B3AC
		public void Dispose()
		{
			if (this.ECB.IsCreated)
			{
				if (this.PlaybackOnDispose)
				{
					this.Playback();
				}
				this.ECB.Dispose();
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0003D1D4 File Offset: 0x0003B3D4
		public static implicit operator EntityContext(EntityManager em)
		{
			return new EntityContext(em);
		}

		// Token: 0x04000C58 RID: 3160
		private EntityContext.EntityContextMode Mode;

		// Token: 0x04000C59 RID: 3161
		private EntityManager Manager;

		// Token: 0x04000C5A RID: 3162
		private EntityCommandBuffer ECB;

		// Token: 0x04000C5B RID: 3163
		private EntityCommandBuffer.ParallelWriter ECBPW;

		// Token: 0x04000C5C RID: 3164
		private int SortKey;

		// Token: 0x04000C5D RID: 3165
		private bool PlaybackOnDispose;

		// Token: 0x020004C9 RID: 1225
		public enum EntityContextMode
		{
			// Token: 0x04000C5F RID: 3167
			EntityManager,
			// Token: 0x04000C60 RID: 3168
			EntityCommandBuffer,
			// Token: 0x04000C61 RID: 3169
			Parallel
		}
	}
}
