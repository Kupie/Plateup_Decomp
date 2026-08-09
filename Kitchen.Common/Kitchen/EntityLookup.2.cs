using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004CE RID: 1230
	public struct EntityLookup<T1, T2, T3> : IDisposable where T1 : struct, IComponentData where T2 : struct, IComponentData where T3 : struct, IComponentData
	{
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0003D281 File Offset: 0x0003B481
		public bool HasT2
		{
			get
			{
				return typeof(T2) != typeof(NullType);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x0003D29C File Offset: 0x0003B49C
		public bool HasT3
		{
			get
			{
				return typeof(T3) != typeof(NullType);
			}
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x0003D2B7 File Offset: 0x0003B4B7
		public EntityLookup(EntityQuery query)
		{
			this.Query = query;
			this.EntityArray = default(NativeArray<Entity>);
			this.T1Array = default(NativeArray<T1>);
			this.T2Array = default(NativeArray<T2>);
			this.T3Array = default(NativeArray<T3>);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0003D2F0 File Offset: 0x0003B4F0
		public void Build()
		{
			this.EntityArray = this.Query.ToEntityArray(Allocator.Temp);
			this.T1Array = this.Query.ToComponentDataArray<T1>(Allocator.Temp);
			if (this.HasT2)
			{
				this.T2Array = this.Query.ToComponentDataArray<T2>(Allocator.Temp);
			}
			if (this.HasT3)
			{
				this.T3Array = this.Query.ToComponentDataArray<T3>(Allocator.Temp);
			}
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x0003D358 File Offset: 0x0003B558
		public EntityDataEnumerator<T1, T2, T3> Iterate()
		{
			if (this.EntityArray == default(NativeArray<Entity>))
			{
				this.Build();
			}
			return new EntityDataEnumerator<T1, T2, T3>(this);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0003D38C File Offset: 0x0003B58C
		public int Count
		{
			get
			{
				if (this.EntityArray == default(NativeArray<Entity>))
				{
					this.Build();
				}
				return this.EntityArray.Length;
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0003D3C0 File Offset: 0x0003B5C0
		public EntityData<T1, T2, T3> Get(int i)
		{
			if (this.EntityArray == default(NativeArray<Entity>))
			{
				this.Build();
			}
			if (i < 0 || i >= this.EntityArray.Length)
			{
				return default(EntityData<T1, T2, T3>);
			}
			return this.GetInternal(i);
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0003D40C File Offset: 0x0003B60C
		private EntityData<T1, T2, T3> GetInternal(int i)
		{
			return new EntityData<T1, T2, T3>
			{
				Entity = this.EntityArray[i],
				Value1 = this.T1Array[i],
				Value2 = (this.HasT2 ? this.T2Array[i] : default(T2)),
				Value3 = (this.HasT3 ? this.T3Array[i] : default(T3))
			};
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x0003D494 File Offset: 0x0003B694
		public void Dispose()
		{
			if (this.EntityArray != default(NativeArray<Entity>))
			{
				this.EntityArray.Dispose();
			}
			if (this.T1Array != default(NativeArray<T1>))
			{
				this.T1Array.Dispose();
			}
			if (this.T2Array != default(NativeArray<T2>))
			{
				this.T2Array.Dispose();
			}
			if (this.T3Array != default(NativeArray<T3>))
			{
				this.T3Array.Dispose();
			}
		}

		// Token: 0x04000C68 RID: 3176
		public EntityQuery Query;

		// Token: 0x04000C69 RID: 3177
		private NativeArray<Entity> EntityArray;

		// Token: 0x04000C6A RID: 3178
		private NativeArray<T1> T1Array;

		// Token: 0x04000C6B RID: 3179
		private NativeArray<T2> T2Array;

		// Token: 0x04000C6C RID: 3180
		private NativeArray<T3> T3Array;
	}
}
