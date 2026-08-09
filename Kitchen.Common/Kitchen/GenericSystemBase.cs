using System;
using System.Collections.Generic;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200049C RID: 1180
	public abstract class GenericSystemBase : SystemBase, IPersist
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000399FD File Offset: 0x00037BFD
		protected PopupUtilities PopupUtilities
		{
			get
			{
				return base.World.GetExistingSystem<PopupUtilities>();
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00039A0A File Offset: 0x00037C0A
		protected TransitionUtilities TransitionUtilities
		{
			get
			{
				return base.World.GetExistingSystem<TransitionUtilities>();
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00039A17 File Offset: 0x00037C17
		protected EntityViewManager EntityViewManager
		{
			get
			{
				return base.World.GetExistingSystem<EntityViewManager>();
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00039A24 File Offset: 0x00037C24
		protected AssetDirectory AssetDirectory
		{
			get
			{
				return base.EntityManager.GetSharedComponentData<CViewDirectory>(this._SingletonEntityQuery_SAssetDirectory_9.GetSingletonEntity()).Directory;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x00039A5C File Offset: 0x00037C5C
		protected Transform UIContainer
		{
			get
			{
				return base.EntityManager.GetSharedComponentData<CViewDirectory>(this._SingletonEntityQuery_SAssetDirectory_9.GetSingletonEntity()).UIContainer;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00039A94 File Offset: 0x00037C94
		protected Bounds UIBounds
		{
			get
			{
				return base.EntityManager.GetSharedComponentData<CViewDirectory>(this._SingletonEntityQuery_SAssetDirectory_9.GetSingletonEntity()).UIBounds;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x00039ACC File Offset: 0x00037CCC
		protected Camera UICamera
		{
			get
			{
				return base.EntityManager.GetSharedComponentData<CViewDirectory>(this._SingletonEntityQuery_SAssetDirectory_9.GetSingletonEntity()).UICamera;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x00039B02 File Offset: 0x00037D02
		protected GameData Data
		{
			get
			{
				return GameData.Main;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x00039B09 File Offset: 0x00037D09
		protected new SGameTime Time
		{
			get
			{
				return this._SingletonEntityQuery_SGameTime_10.GetSingleton<SGameTime>();
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000CFB RID: 3323 RVA: 0x00039B19 File Offset: 0x00037D19
		protected IViewRouter Router
		{
			get
			{
				return base.World.GetExistingSystem<RouterManager>().Entrypoint;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00039B2B File Offset: 0x00037D2B
		protected TileManager TileManager
		{
			get
			{
				return base.World.GetExistingSystem<TileManager>();
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00039B38 File Offset: 0x00037D38
		protected DynamicBuffer<CLayoutRoomTile> Tiles
		{
			get
			{
				return base.GetBuffer<CLayoutRoomTile>(this._SingletonEntityQuery_SLayout_11.GetSingletonEntity());
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x00039B51 File Offset: 0x00037D51
		protected DynamicBuffer<CLayoutOccupant> Occupants
		{
			get
			{
				return base.GetBuffer<CLayoutOccupant>(this._SingletonEntityQuery_SLayout_11.GetSingletonEntity());
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x00039B6C File Offset: 0x00037D6C
		protected Bounds Bounds
		{
			get
			{
				Entity entity;
				CBounds cbounds;
				if (this.RequireEntity<SLayout>(out entity) && this.Require<CBounds>(entity, out cbounds))
				{
					return cbounds.Bounds;
				}
				return default(Bounds);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00039BA0 File Offset: 0x00037DA0
		protected NativeArray<CLayoutRoomTile> GetTiles
		{
			get
			{
				return this.Tiles.ToNativeArray(Allocator.TempJob);
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00039BBC File Offset: 0x00037DBC
		protected Vector3 GetFallbackTile()
		{
			return this.GetFrontDoor(true) - new Vector3(0f, 0f, 1f);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00039BE0 File Offset: 0x00037DE0
		protected Vector3 GetFrontDoor(bool get_external_tile = false)
		{
			Entity entity;
			if (!base.TryGetSingletonEntity<SLayout>(out entity) || !base.HasComponent<CFrontDoorMarker>(entity))
			{
				return Vector3.zero;
			}
			Vector3 location = base.GetComponent<CFrontDoorMarker>(entity).Location;
			if (get_external_tile)
			{
				return location - new Vector3(0f, 0f, 1f);
			}
			return location;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00039C34 File Offset: 0x00037E34
		protected Vector3 GetRerollTile()
		{
			Vector3 frontDoor = this.GetFrontDoor(true);
			int num = ((frontDoor.x > 0f) ? (-1) : 1);
			return frontDoor + new Vector3((float)(num * 3), 0f, 0f);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00039C74 File Offset: 0x00037E74
		protected Vector3 GetNameplateTile()
		{
			Vector3 nameplateTile = Decorator.GetNameplateTile(this.GetFrontDoor(false));
			return new Vector3(nameplateTile.x, 0f, nameplateTile.z);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00039CA4 File Offset: 0x00037EA4
		protected Vector3 GetPracticeTile()
		{
			Vector3 frontDoor = this.GetFrontDoor(true);
			int num = ((frontDoor.x > 0f) ? (-1) : 1);
			return frontDoor + new Vector3((float)(num * 4), 0f, 0f);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00039CE2 File Offset: 0x00037EE2
		protected void GetReservedTiles(List<Vector3> output)
		{
			output.Add(this.GetNameplateTile());
			output.Add(this.GetRerollTile());
			output.Add(this.GetPracticeTile());
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00039D08 File Offset: 0x00037F08
		protected List<Vector3> GetPostTiles(bool force_inside = false)
		{
			this.TileManager.InvalidateTileCache();
			List<Vector3> list = new List<Vector3>();
			Entity entity;
			CBounds cbounds;
			if (!force_inside && !Preferences.Get<bool>(Pref.LettersSpawnInside) && this.RequireEntity<SLayout>(out entity) && this.Require<CBounds>(entity, out cbounds))
			{
				Vector3 frontDoor = this.GetFrontDoor(true);
				Vector3 rerollTile = this.GetRerollTile();
				Vector3 practiceTile = this.GetPracticeTile();
				Vector3 nameplateTile = this.GetNameplateTile();
				float x = cbounds.Bounds.min.x;
				float x2 = cbounds.Bounds.max.x;
				for (float num = x; num < x2; num += 1f)
				{
					if (Math.Abs(num - frontDoor.x) > 0.1f && Math.Abs(num - (frontDoor.x + 1f)) > 0.1f)
					{
						Vector3 vector = new Vector3(num, 0f, frontDoor.z - 1f);
						if (!vector.IsSameTile(rerollTile) && !vector.IsSameTile(practiceTile) && !vector.IsSameTile(nameplateTile) && this.TileManager.GetOccupant(vector, OccupancyLayer.Default) == default(Entity))
						{
							list.Add(vector);
						}
						Vector3 vector2 = new Vector3(num, 0f, frontDoor.z);
						if (!vector2.IsSameTile(rerollTile) && !vector2.IsSameTile(practiceTile) && !vector2.IsSameTile(nameplateTile) && this.TileManager.GetOccupant(vector2, OccupancyLayer.Default) == default(Entity))
						{
							list.Add(vector2);
						}
					}
				}
				return list;
			}
			if (this.Players == default(EntityQuery))
			{
				this.Players = base.GetEntityQuery(new ComponentType[]
				{
					typeof(CPlayer),
					typeof(CPosition)
				});
			}
			Bounds bounds = this.Bounds;
			bounds.Encapsulate(bounds.min - new Vector3(0f, 0f, 2f));
			bounds.Expand(0.1f);
			this.GetPostTemp.Clear();
			List<Vector3> list2;
			using (NativeArray<CPosition> nativeArray = this.Players.ToComponentDataArray<CPosition>(Allocator.Temp))
			{
				foreach (CPosition cposition in nativeArray)
				{
					Vector3 vector3 = cposition.Position.Rounded();
					CLayoutRoomTile tile = this.TileManager.GetTile(vector3);
					if (LayoutHelpers.IsInside(tile.Type, false))
					{
						foreach (LayoutPosition layoutPosition in LayoutHelpers.AllNearbyRange2)
						{
							Vector3 vector4 = vector3 + layoutPosition;
							if (!this.GetPostTemp.Contains(vector4) && this.TileManager.GetTile(vector4).RoomID == tile.RoomID && bounds.Contains(vector4))
							{
								this.GetPostTemp.Add(vector4);
							}
						}
					}
				}
				this.GetPostTemp.ShuffleInPlace<Vector3>();
				list.AddRange(this.GetPostTemp);
				this.GetPostTemp.Clear();
				foreach (CLayoutRoomTile clayoutRoomTile in this.Tiles)
				{
					if (!this.GetPostTemp.Contains(clayoutRoomTile.Position) && !list.Contains(clayoutRoomTile.Position) && LayoutHelpers.IsInside(clayoutRoomTile.Type, false))
					{
						this.GetPostTemp.Add(clayoutRoomTile.Position);
					}
				}
				this.GetPostTemp.ShuffleInPlace<Vector3>();
				list.AddRange(this.GetPostTemp);
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003A178 File Offset: 0x00038378
		protected bool GetComponentOfSingletonHolder<TComp, TSing>(out TComp result) where TComp : struct, IComponentData where TSing : IComponentData
		{
			result = default(TComp);
			return base.HasSingleton<TSing>() && this.GetComponentOfHeld<TComp>(base.GetSingletonEntity<TSing>(), out result);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0003A198 File Offset: 0x00038398
		protected bool HasComponentOfHeld<T>(Entity ent) where T : struct, IComponentData
		{
			if (!base.HasComponent<CItemHolder>(ent))
			{
				return false;
			}
			CItemHolder component = base.GetComponent<CItemHolder>(ent);
			return base.HasComponent<T>(component) && base.HasComponent<T>(component);
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0003A1D4 File Offset: 0x000383D4
		protected bool GetComponentOfHeld<T>(Entity ent, out T result) where T : struct, IComponentData
		{
			result = default(T);
			if (!base.HasComponent<CItemHolder>(ent))
			{
				return false;
			}
			CItemHolder component = base.GetComponent<CItemHolder>(ent);
			if (!base.HasComponent<T>(component))
			{
				return false;
			}
			result = base.GetComponent<T>(component);
			return true;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0003A21E File Offset: 0x0003841E
		protected bool GetEntityOfSingletonHolder<TSing>(out Entity result) where TSing : IComponentData
		{
			result = default(Entity);
			return base.HasSingleton<TSing>() && this.GetHeld(base.GetSingletonEntity<TSing>(), out result);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0003A23E File Offset: 0x0003843E
		protected bool GetHeld(Entity ent, out Entity result)
		{
			result = default(Entity);
			if (!base.HasComponent<CItemHolder>(ent))
			{
				return false;
			}
			result = base.GetComponent<CItemHolder>(ent);
			return true;
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003A268 File Offset: 0x00038468
		protected Entity AddEntity<T>(T t) where T : struct, IComponentData
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(T) });
			base.EntityManager.SetComponentData<T>(entity, t);
			return entity;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003A2B1 File Offset: 0x000384B1
		protected Entity GetEntity<T>() where T : struct, IComponentData
		{
			if (!this.Has<T>())
			{
				this.Set<T>(new T());
			}
			return base.GetSingletonEntity<T>();
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003A2CD File Offset: 0x000384CD
		protected bool RequireEntity<T>(out Entity comp) where T : struct, IComponentData
		{
			comp = default(Entity);
			if (base.HasSingleton<T>())
			{
				comp = base.GetSingletonEntity<T>();
				return true;
			}
			return false;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003A2ED File Offset: 0x000384ED
		protected bool Require<T>(out T comp) where T : struct, IComponentData
		{
			comp = default(T);
			if (base.HasSingleton<T>())
			{
				comp = base.GetSingleton<T>();
				return true;
			}
			return false;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003A310 File Offset: 0x00038510
		protected T GetOrCreate<T>() where T : struct, IComponentData
		{
			T t;
			if (this.Require<T>(out t))
			{
				return t;
			}
			this.Set<T>(new T());
			return new T();
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0003A33A File Offset: 0x0003853A
		protected T GetOrCreate<T>(out Entity ent) where T : struct, IComponentData
		{
			if (this.RequireEntity<T>(out ent))
			{
				return this.GetOrDefault<T>();
			}
			ent = this.Set<T>(new T());
			return new T();
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0003A364 File Offset: 0x00038564
		protected T GetOrDefault<T>() where T : struct, IComponentData
		{
			T t;
			if (this.Require<T>(out t))
			{
				return t;
			}
			return new T();
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x0003A384 File Offset: 0x00038584
		protected T GetOrDefault<T>(Entity e) where T : struct, IComponentData
		{
			T t;
			if (this.Require<T>(e, out t))
			{
				return t;
			}
			return new T();
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x0003A3A4 File Offset: 0x000385A4
		protected Entity New<T>(T val) where T : struct, IComponentData
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(T) });
			base.EntityManager.AddComponentData<T>(entity, val);
			return entity;
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0003A3EE File Offset: 0x000385EE
		protected bool Has<T>() where T : struct, IComponentData
		{
			return base.HasSingleton<T>();
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x0003A3F6 File Offset: 0x000385F6
		protected bool Has<T>(Entity e) where T : struct, IComponentData
		{
			return base.HasComponent<T>(e);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0003A400 File Offset: 0x00038600
		protected bool HasBuffer<T>(Entity e) where T : struct, IBufferElementData
		{
			return base.EntityManager.HasComponent<T>(e);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0003A41C File Offset: 0x0003861C
		protected Entity Set<T>() where T : struct, IComponentData
		{
			Entity entity;
			if (!base.TryGetSingletonEntity<T>(out entity))
			{
				Entity entity2 = base.EntityManager.CreateEntity();
				base.EntityManager.AddComponent<T>(entity2);
				return entity2;
			}
			return entity;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0003A458 File Offset: 0x00038658
		protected void Set<T>(Entity e) where T : struct, IComponentData
		{
			if (this.Has<T>(e))
			{
				return;
			}
			base.EntityManager.AddComponent<T>(e);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0003A480 File Offset: 0x00038680
		protected void Unset<T>(Entity e) where T : struct, IComponentData
		{
			if (!this.Has<T>(e))
			{
				return;
			}
			base.EntityManager.RemoveComponent<T>(e);
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0003A4A8 File Offset: 0x000386A8
		protected void Unset<T>() where T : struct, IComponentData
		{
			Entity entity = this.GetEntity<T>();
			if (entity == default(Entity))
			{
				return;
			}
			base.EntityManager.RemoveComponent<T>(entity);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0003A4E0 File Offset: 0x000386E0
		protected Entity Set<T>(T t) where T : struct, IComponentData
		{
			Entity entity;
			if (!base.TryGetSingletonEntity<T>(out entity))
			{
				Entity entity2 = base.EntityManager.CreateEntity();
				base.EntityManager.AddComponentData<T>(entity2, t);
				return entity2;
			}
			base.EntityManager.SetComponentData<T>(entity, t);
			return entity;
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0003A52C File Offset: 0x0003872C
		protected void Set<T>(Entity e, T t) where T : struct, IComponentData
		{
			if (this.IsZeroSized<T>())
			{
				if (!this.Has<T>(e))
				{
					base.EntityManager.AddComponent<T>(e);
					return;
				}
			}
			else
			{
				if (!this.Has<T>(e))
				{
					base.EntityManager.AddComponentData<T>(e, t);
					return;
				}
				base.EntityManager.SetComponentData<T>(e, t);
			}
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0003A588 File Offset: 0x00038788
		protected void Clear<T>() where T : struct, IComponentData
		{
			Entity entity;
			if (base.TryGetSingletonEntity<T>(out entity))
			{
				base.EntityManager.DestroyEntity(entity);
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0003A5AE File Offset: 0x000387AE
		private bool IsZeroSized<T>()
		{
			return TypeManager.GetTypeInfo(TypeManager.GetTypeIndex<T>()).IsZeroSized;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0003A5BF File Offset: 0x000387BF
		protected bool Require<T>(Entity e, out T comp) where T : struct, IComponentData
		{
			comp = default(T);
			if (base.HasComponent<T>(e))
			{
				comp = (this.IsZeroSized<T>() ? new T() : base.GetComponent<T>(e));
				return true;
			}
			return false;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0003A5F0 File Offset: 0x000387F0
		protected bool Require<T>(Entity e, out DynamicBuffer<T> comp) where T : struct, IBufferElementData
		{
			return this.RequireBuffer<T>(e, out comp);
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0003A5FC File Offset: 0x000387FC
		protected bool RequireBuffer<T>(Entity e, out DynamicBuffer<T> comp) where T : struct, IBufferElementData
		{
			comp = default(DynamicBuffer<T>);
			if (base.EntityManager.HasComponent<T>(e))
			{
				comp = base.GetBuffer<T>(e);
				return true;
			}
			return false;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x000034D0 File Offset: 0x000016D0
		protected virtual void Initialise()
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0003A631 File Offset: 0x00038831
		protected BufferContainerSystem BufferSystem
		{
			get
			{
				if (this._BufferSystem == null)
				{
					this._BufferSystem = base.World.GetOrCreateSystem<BufferContainerSystem>();
				}
				return this._BufferSystem;
			}
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x0003A652 File Offset: 0x00038852
		protected EntityCommandBuffer GetCommandBuffer(ECB ecb)
		{
			return this.BufferSystem.GetCommandBuffer(ecb);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0003A660 File Offset: 0x00038860
		protected sealed override void OnCreate()
		{
			this._BufferSystem = base.World.GetOrCreateSystem<BufferContainerSystem>();
			this.Initialise();
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0003A679 File Offset: 0x00038879
		public virtual void PostInitialisation()
		{
			this.CreateDataEntity();
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x0003A684 File Offset: 0x00038884
		protected virtual void CreateDataEntity()
		{
			this.DataEntity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(GenericSystemBase.CSystemDataMarker) });
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0003A6C4 File Offset: 0x000388C4
		protected virtual T GetData<T>() where T : struct, IComponentData
		{
			return base.EntityManager.GetComponentData<T>(this.DataEntity);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void BeforeLoading(SaveSystemType system_type)
		{
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void AfterLoading(SaveSystemType system_type)
		{
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void BeforeSaving(SaveSystemType system_type)
		{
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void AfterSaving(SaveSystemType system_type)
		{
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x0003A6E8 File Offset: 0x000388E8
		protected override void OnDestroy()
		{
			base.OnDestroy();
			base.EntityManager.DestroyEntity(this.DataEntity);
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0003A710 File Offset: 0x00038910
		protected void StartSceneTransition(SceneType next)
		{
			if (base.HasSingleton<SPerformSceneTransition>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SPerformSceneTransition),
				typeof(CDoNotPersist)
			});
			base.EntityManager.AddComponentData<SPerformSceneTransition>(entity, new SPerformSceneTransition
			{
				NextScene = next
			});
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0003A788 File Offset: 0x00038988
		protected void MarkTransitionStageCompleted()
		{
			if (!base.HasSingleton<SPerformSceneTransition>())
			{
				Debug.LogWarning("Transitioning with no transition marker, reverting to franchise mode");
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformSceneTransition) });
				this._SingletonEntityQuery_SPerformSceneTransition_12.SetSingleton<SPerformSceneTransition>(new SPerformSceneTransition
				{
					NextScene = SceneType.Franchise
				});
				return;
			}
			SPerformSceneTransition singleton = this._SingletonEntityQuery_SPerformSceneTransition_13.GetSingleton<SPerformSceneTransition>();
			singleton.StageComplete = true;
			this._SingletonEntityQuery_SPerformSceneTransition_12.SetSingleton<SPerformSceneTransition>(singleton);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0003A845 File Offset: 0x00038A45
		public EntityQuery GetQuery(QueryHelper helper)
		{
			return base.GetEntityQuery(new EntityQueryDesc[] { helper });
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0003A85C File Offset: 0x00038A5C
		[Obsolete("Use TileManager.ClearOccupants instead")]
		protected void ClearOccupants()
		{
			this.TileManager.ClearOccupants();
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0003A869 File Offset: 0x00038A69
		[Obsolete("Use TileManager.SetOccupant instead")]
		protected void SetOccupant(Vector3 position, Entity e, OccupancyLayer layer = OccupancyLayer.Default)
		{
			this.TileManager.SetOccupant(position, e, layer);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0003A87E File Offset: 0x00038A7E
		[Obsolete("Use TileManager.GetOccupant instead")]
		protected Entity GetOccupant(Vector3 position, OccupancyLayer layer = OccupancyLayer.Default)
		{
			return this.TileManager.GetOccupant(position, layer);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0003A892 File Offset: 0x00038A92
		[Obsolete("Use TileManager.GetPrimaryOccupant instead")]
		protected Entity GetPrimaryOccupant(Vector3 position)
		{
			return this.TileManager.GetPrimaryOccupant(position);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0003A8A5 File Offset: 0x00038AA5
		[Obsolete("Use TileManager.GetRoom instead")]
		protected int GetRoom(Vector3 position)
		{
			return this.TileManager.GetRoom(position);
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0003A8B8 File Offset: 0x00038AB8
		[Obsolete("Use TileManager.GetTile instead")]
		protected CLayoutRoomTile GetTile(Vector3 position)
		{
			return this.TileManager.GetTile(position);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0003A8CB File Offset: 0x00038ACB
		[Obsolete("Use TileManager.CanReach instead")]
		protected bool CanReach(Vector3 from, Vector3 to, bool do_not_swap = false)
		{
			return this.TileManager.CanReach(from, to, do_not_swap);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0003A8E5 File Offset: 0x00038AE5
		[Obsolete("Use TileManager.GetRoadMarker instead")]
		protected Vector3 GetRoadMarker()
		{
			return this.TileManager.GetRoadMarker();
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0003A908 File Offset: 0x00038B08
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SAssetDirectory_9 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SAssetDirectory>() });
			this._SingletonEntityQuery_SGameTime_10 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SGameTime>() });
			this._SingletonEntityQuery_SLayout_11 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLayout>() });
			this._SingletonEntityQuery_SPerformSceneTransition_12 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SPerformSceneTransition>() });
			this._SingletonEntityQuery_SPerformSceneTransition_13 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformSceneTransition>() });
		}

		// Token: 0x04000BF8 RID: 3064
		private EntityQuery Players;

		// Token: 0x04000BF9 RID: 3065
		private List<Vector3> GetPostTemp = new List<Vector3>();

		// Token: 0x04000BFA RID: 3066
		protected BufferContainerSystem _BufferSystem;

		// Token: 0x04000BFB RID: 3067
		public Entity DataEntity;

		// Token: 0x04000BFC RID: 3068
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SAssetDirectory_9;

		// Token: 0x04000BFD RID: 3069
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SGameTime_10;

		// Token: 0x04000BFE RID: 3070
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLayout_11;

		// Token: 0x04000BFF RID: 3071
		private EntityQuery _SingletonEntityQuery_SPerformSceneTransition_12;

		// Token: 0x04000C00 RID: 3072
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformSceneTransition_13;

		// Token: 0x0200049D RID: 1181
		protected struct CSystemDataMarker : IComponentData
		{
		}
	}
}
