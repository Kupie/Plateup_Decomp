using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020004D3 RID: 1235
	public static class EntityQueryExtensions
	{
		// Token: 0x06000E47 RID: 3655 RVA: 0x0003D81C File Offset: 0x0003BA1C
		public static DataObjectList AsDataObjectList<T>(this EntityQuery eq, Func<T, int> map) where T : struct, IComponentData
		{
			DataObjectList dataObjectList2;
			using (EntityLookup<T, NullType, NullType> entityLookup = EntityLookup.Create<T>(eq))
			{
				DataObjectList dataObjectList = default(DataObjectList);
				foreach (EntityData<T, NullType, NullType> entityData in entityLookup.Iterate())
				{
					dataObjectList.Add(map(entityData.Value1));
				}
				dataObjectList2 = dataObjectList;
			}
			return dataObjectList2;
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0003D898 File Offset: 0x0003BA98
		public static void RunForEach<T>(this EntityQuery eq, Action<Entity, T> func) where T : struct, IComponentData
		{
			using (NativeArray<Entity> nativeArray = eq.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<T> nativeArray2 = eq.ToComponentDataArray<T>(Allocator.Temp))
				{
					for (int i = 0; i < nativeArray.Length; i++)
					{
						func(nativeArray[i], nativeArray2[i]);
					}
				}
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0003D91C File Offset: 0x0003BB1C
		public static Entity First(this EntityQuery eq)
		{
			Entity entity;
			using (NativeArray<Entity> nativeArray = eq.ToEntityArray(Allocator.Temp))
			{
				if (nativeArray.Length <= 0)
				{
					entity = default(Entity);
					entity = entity;
				}
				else
				{
					entity = nativeArray[0];
				}
			}
			return entity;
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0003D974 File Offset: 0x0003BB74
		public static Entity First<T>(this EntityQuery eq, out T value) where T : struct, IComponentData
		{
			Entity entity;
			using (NativeArray<Entity> nativeArray = eq.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<T> nativeArray2 = eq.ToComponentDataArray<T>(Allocator.Temp))
				{
					if (nativeArray.Length <= 0)
					{
						value = default(T);
						entity = default(Entity);
						entity = entity;
					}
					else
					{
						Entity entity2 = nativeArray[0];
						value = nativeArray2[0];
						entity = entity2;
					}
				}
			}
			return entity;
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0003DA04 File Offset: 0x0003BC04
		public static T First<T>(this EntityQuery eq) where T : struct, IComponentData
		{
			T t2;
			using (NativeArray<T> nativeArray = eq.ToComponentDataArray<T>(Allocator.Temp))
			{
				T t = nativeArray[0];
				if (nativeArray.Length <= 0)
				{
					t2 = default(T);
					t2 = t2;
				}
				else
				{
					t2 = t;
				}
			}
			return t2;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0003DA5C File Offset: 0x0003BC5C
		public static T FirstMatching<T>(this EntityQuery eq, Func<T, bool> condition) where T : struct, IComponentData
		{
			NativeArray<T> nativeArray = eq.ToComponentDataArray<T>(Allocator.Temp);
			T t = default(T);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				if (condition(nativeArray[i]))
				{
					t = nativeArray[i];
					break;
				}
			}
			nativeArray.Dispose();
			return t;
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0003DAB0 File Offset: 0x0003BCB0
		public static Entity FirstMatchingEntity<T>(this EntityQuery eq, Func<T, bool> condition) where T : struct, IComponentData
		{
			Entity entity;
			using (NativeArray<T> nativeArray = eq.ToComponentDataArray<T>(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = eq.ToEntityArray(Allocator.Temp))
				{
					for (int i = 0; i < nativeArray.Length; i++)
					{
						if (condition(nativeArray[i]))
						{
							return nativeArray2[i];
						}
					}
					entity = default(Entity);
				}
			}
			return entity;
		}
	}
}
