using System;
using System.Collections.Generic;
using Controllers;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000550 RID: 1360
	public class LocalViewRouter : IViewRouter
	{
		// Token: 0x06001013 RID: 4115 RVA: 0x00042F64 File Offset: 0x00041164
		public LocalViewRouter(AssetDirectory directory, EntityViewManager manager, Transform ui_container, ViewBoundsMaintainer bounds_maintainer, Bounds ui_bounds)
		{
			this.AssetDirectory = directory;
			this.UIContainer = ui_container;
			this.Manager = manager;
			this.BoundsMaintainer = bounds_maintainer;
			this.Containers = new Dictionary<ViewType, GameObject>();
			this.CachedBroadcasts = new Queue<LocalViewRouter.CachedBroadcast>();
			this.UpdateBounds(ui_bounds);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00042FC8 File Offset: 0x000411C8
		public void UpdateBounds(Bounds ui_bounds)
		{
			this.UICamBounds = ui_bounds;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00042FD1 File Offset: 0x000411D1
		public void SetBroadcastTarget(IViewRouter router)
		{
			this.ResponseTarget = router;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00042FDC File Offset: 0x000411DC
		public void Update()
		{
			int count = this.CachedBroadcasts.Count;
			for (int i = 0; i < count; i++)
			{
				LocalViewRouter.CachedBroadcast cachedBroadcast = this.CachedBroadcasts.Dequeue();
				if (cachedBroadcast.Lifetime > 0)
				{
					bool flag = false;
					try
					{
						flag = this.HandleUpdate<IViewData>(cachedBroadcast.View, cachedBroadcast.Data, cachedBroadcast.Type);
					}
					catch (Exception ex)
					{
						Debug.LogError(string.Format("Failed to handle broadcast {0}", cachedBroadcast.Type));
						Debug.LogException(ex);
					}
					if (!flag)
					{
						this.CacheUpdate(cachedBroadcast.View, cachedBroadcast.Data, cachedBroadcast.Type, cachedBroadcast.Lifetime - 1);
					}
				}
			}
			foreach (KeyValuePair<ViewIdentifier, IObjectView> keyValuePair in this.Manager.EntityViews)
			{
				keyValuePair.Value.PerformUpdate();
				IResponsiveObject responsiveObject = keyValuePair.Value as IResponsiveObject;
				IResponseData responseData;
				if (responsiveObject != null && responsiveObject.HasStateUpdate(out responseData))
				{
					this.BroadcastCommand<ResponseUpdateCommand>(new ResponseUpdateCommand(responseData, responsiveObject.ResponseType, keyValuePair.Key));
				}
			}
			this.UpdateScreenPositions();
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00043114 File Offset: 0x00041314
		public void BroadcastUpdate<T>(ViewIdentifier id, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
			bool flag = false;
			try
			{
				flag = this.HandleUpdate<T>(id, data, type);
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Failed to handle broadcast {0}", type));
				Debug.LogException(ex);
			}
			if (!flag)
			{
				this.CacheUpdate(id, data, type, 10);
			}
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00043170 File Offset: 0x00041370
		private void CacheUpdate(ViewIdentifier entity, IViewData data, MessageType type, int lifetime)
		{
			this.CachedBroadcasts.Enqueue(new LocalViewRouter.CachedBroadcast
			{
				View = entity,
				Data = data,
				Type = type,
				Lifetime = lifetime - 1
			});
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x000431B4 File Offset: 0x000413B4
		private bool HandleUpdate<T>(ViewIdentifier e, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
			bool flag;
			try
			{
				switch (type)
				{
				case MessageType.ViewUpdate:
				{
					IObjectView objectView;
					if (!this.GetView(e, out objectView))
					{
						return false;
					}
					this.UpdateView<T>(e, data);
					return true;
				}
				case MessageType.ViewReparent:
				{
					IObjectView objectView;
					if (!this.GetView(e, out objectView))
					{
						return false;
					}
					if (data is ItemHolderView.ItemHolderData)
					{
						ItemHolderView.ItemHolderData itemHolderData = data as ItemHolderView.ItemHolderData;
						if (!itemHolderData.Item.IsNullEntity && !this.GetView(itemHolderData.Item, out objectView))
						{
							return false;
						}
						this.UpdateViewParent(e, itemHolderData);
					}
					return true;
				}
				case MessageType.SpecificViewUpdate:
				{
					IObjectView objectView;
					if (!this.GetView(e, out objectView))
					{
						return false;
					}
					ISpecificViewData specificViewData = data as ISpecificViewData;
					if (specificViewData != null)
					{
						if (!this.UpdateSpecificView<ISpecificViewData>(e, specificViewData))
						{
							return false;
						}
					}
					else
					{
						Debug.LogWarning(string.Format("Specific broadcast contained non-specific data {0}", e));
					}
					return true;
				}
				case MessageType.CreateView:
					if (data is CreateViewData)
					{
						CreateViewData createViewData = data as CreateViewData;
						this.CreateNewView(e, createViewData.ViewType, createViewData.ViewMode, createViewData.IsRedraw);
					}
					else
					{
						Debug.LogWarning("Create view broadcast without create view data");
					}
					return true;
				case MessageType.DestroyView:
				{
					IObjectView objectView;
					if (!this.GetView(e, out objectView))
					{
						return false;
					}
					if (data is DestroyViewData)
					{
						DestroyViewData destroyViewData = data as DestroyViewData;
						if (destroyViewData.PurgeCacheOnly)
						{
							return true;
						}
						this.RemoveView(e);
					}
					else
					{
						Debug.LogWarning("Destroy view broadcast without destroy view data");
					}
					return true;
				}
				case MessageType.ViewPositionUpdate:
				{
					IObjectView objectView;
					if (!this.GetView(e, out objectView))
					{
						return false;
					}
					if (data is UpdateViewPositionData)
					{
						UpdateViewPositionData updateViewPositionData = data as UpdateViewPositionData;
						this.UpdateViewPosition(e, updateViewPositionData);
					}
					return true;
				}
				case MessageType.MaintainInBounds:
				{
					IObjectView objectView2;
					if (!this.GetView(e, out objectView2))
					{
						return false;
					}
					if (data is MaintainInViewData)
					{
						MaintainInViewData maintainInViewData = data as MaintainInViewData;
						maintainInViewData.View = e;
						this.MaintainInView(maintainInViewData, objectView2);
					}
					else
					{
						Debug.LogWarning("Maintain in view broadcast without correct data");
					}
					return true;
				}
				}
				flag = true;
			}
			catch (Exception ex)
			{
				if (PlatformSettings.IsEditor)
				{
					if (this.SuppressErrors.Contains(e))
					{
						return false;
					}
					this.SuppressErrors.Add(e);
				}
				Debug.LogError(string.Format("Failed to update view {0}/{1}", e, type));
				Debug.LogError(string.Format("Failed to update view {0}/{1}", ex, type));
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0004348C File Offset: 0x0004168C
		public void BroadcastCommand<T>(T update) where T : ICommandUpdate
		{
			ICommandUpdate commandUpdate = update;
			if (commandUpdate != null && commandUpdate.SourceIdentifier != InputSourceIdentifier.Identifier)
			{
				return;
			}
			IViewRouter responseTarget = this.ResponseTarget;
			if (responseTarget == null)
			{
				return;
			}
			responseTarget.BroadcastCommand<T>(update);
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x000434C7 File Offset: 0x000416C7
		private GameObject GetPrefab(ViewType view_type)
		{
			return this.AssetDirectory.ViewPrefabs[view_type];
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x000434DA File Offset: 0x000416DA
		private bool GetView(ViewIdentifier e, out IObjectView view)
		{
			return this.Manager.EntityViews.TryGetValue(e, out view);
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x000434F0 File Offset: 0x000416F0
		private void UpdateScreenPositions()
		{
			foreach (KeyValuePair<ViewIdentifier, UpdateViewPositionData> keyValuePair in this.PositionCache)
			{
				IObjectView objectView;
				if (this.GetView(keyValuePair.Key, out objectView))
				{
					objectView.SetPosition(this.MapPositionToGameSpace(keyValuePair.Value));
				}
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00043560 File Offset: 0x00041760
		private void RemoveFromPositionCache(ViewIdentifier identifier)
		{
			this.PositionCache.Remove(identifier);
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00043570 File Offset: 0x00041770
		private void UpdateView<T>(ViewIdentifier entity, T data) where T : IViewData
		{
			IObjectView objectView;
			if (this.GetView(entity, out objectView))
			{
				IUpdatableObject updatableObject = objectView as IUpdatableObject;
				if (updatableObject != null)
				{
					try
					{
						updatableObject.UpdateData(data);
					}
					catch (Exception ex)
					{
						Debug.LogException(ex);
					}
				}
			}
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x000435B8 File Offset: 0x000417B8
		private void UpdateViewPosition(ViewIdentifier id, UpdateViewPositionData pos)
		{
			IObjectView objectView;
			if (this.Manager.EntityViews.TryGetValue(id, out objectView))
			{
				objectView.SetPosition(this.MapPositionToGameSpace(pos));
				if (pos.Mode != ViewMode.World)
				{
					this.PositionCache[id] = pos;
				}
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x000435FC File Offset: 0x000417FC
		private UpdateViewPositionData MapPositionToGameSpace(UpdateViewPositionData pos)
		{
			if (pos.Mode == ViewMode.World)
			{
				return pos;
			}
			if (pos.Mode == ViewMode.WorldToScreen)
			{
				pos.Position = ViewHelpers.WorldToScreen(Camera.main, pos.Position);
			}
			pos.Position = ViewHelpers.ScaleToBounds(this.UICamBounds, pos.Position);
			return pos;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0004364C File Offset: 0x0004184C
		private void UpdateViewParent(ViewIdentifier id, ItemHolderView.ItemHolderData data)
		{
			IObjectView objectView;
			if (!this.Manager.EntityViews.TryGetValue(id, out objectView))
			{
				return;
			}
			IObjectView objectView2;
			if (!this.Manager.EntityViews.TryGetValue(data.Item, out objectView2))
			{
				objectView2 = null;
			}
			this.RemoveFromPositionCache(id);
			objectView.SetHeldItem(objectView2, data.IsStorage ? data.StorageIndex : (-1), data.IsTool);
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000436B0 File Offset: 0x000418B0
		private bool UpdateSpecificView<T>(ViewIdentifier id, T specific_view_data) where T : ISpecificViewData
		{
			IObjectView objectView;
			if (!this.Manager.EntityViews.TryGetValue(id, out objectView))
			{
				return false;
			}
			IUpdatableObject relevantSubview = specific_view_data.GetRelevantSubview(objectView);
			if (relevantSubview == null)
			{
				return false;
			}
			MonoBehaviour monoBehaviour = relevantSubview as MonoBehaviour;
			if (monoBehaviour != null && monoBehaviour == null)
			{
				return false;
			}
			try
			{
				relevantSubview.UpdateData(specific_view_data);
			}
			catch (Exception ex)
			{
				Debug.LogWarning(ex);
			}
			ISpecificViewResponse specificViewResponse = relevantSubview as ISpecificViewResponse;
			if (specificViewResponse != null)
			{
				specificViewResponse.SetCallback(delegate(IResponseData r, Type t)
				{
					this.BroadcastCommand<ResponseUpdateCommand>(new ResponseUpdateCommand(r, t, id));
				});
			}
			return true;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0004375C File Offset: 0x0004195C
		private void MaintainInView(MaintainInViewData mvd, IObjectView view)
		{
			ViewBoundsMaintainer boundsMaintainer = this.BoundsMaintainer;
			if (boundsMaintainer == null)
			{
				return;
			}
			boundsMaintainer.Update(view, mvd);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00043770 File Offset: 0x00041970
		private void RemoveView(ViewIdentifier id)
		{
			IObjectView objectView;
			if (this.Manager.EntityViews.TryGetValue(id, out objectView))
			{
				objectView.Remove();
				this.Manager.EntityViews.Remove(id);
			}
			this.RemoveFromPositionCache(id);
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000437B4 File Offset: 0x000419B4
		private IObjectView CreateNewView(ViewIdentifier id, ViewType view_type, ViewMode view_mode, bool is_redraw = false)
		{
			if (this.Manager.EntityViews.ContainsKey(id))
			{
				if (is_redraw)
				{
					return this.Manager.EntityViews[id];
				}
				this.Manager.EntityViews[id].Remove();
				this.Manager.EntityViews.Remove(id);
			}
			bool flag = view_mode == ViewMode.Screen || view_mode == ViewMode.WorldToScreen;
			GameObject gameObject = null;
			try
			{
				gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.GetPrefab(view_type));
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Failed to instantiate {0}", view_type));
				Debug.LogError(ex);
				return null;
			}
			if (PlatformSettings.IsEditor)
			{
				gameObject.name = string.Format("{0} - {1}", view_type, id.Identifier);
			}
			if (flag)
			{
				gameObject.transform.parent = this.UIContainer;
				gameObject.transform.localPosition = Vector3.zero;
			}
			else
			{
				GameObject gameObject2;
				if (!this.Containers.TryGetValue(view_type, out gameObject2))
				{
					gameObject2 = new GameObject(string.Format("{0}", view_type));
					this.Containers[view_type] = gameObject2;
				}
				gameObject.transform.parent = gameObject2.transform;
			}
			IObjectView component = gameObject.GetComponent<IObjectView>();
			try
			{
				component.Initialise();
			}
			catch (Exception ex2)
			{
				Debug.LogError(string.Format("Failed to initialise view {0}: {1}", gameObject.name, ex2));
			}
			this.Manager.EntityViews.Add(id, component);
			return component;
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00043940 File Offset: 0x00041B40
		public void Dispose()
		{
			foreach (KeyValuePair<ViewType, GameObject> keyValuePair in this.Containers)
			{
				if (PlatformSettings.IsEditor)
				{
					global::UnityEngine.Object.DestroyImmediate(keyValuePair.Value);
				}
				else
				{
					global::UnityEngine.Object.Destroy(keyValuePair.Value);
				}
			}
			this.CachedBroadcasts.Clear();
		}

		// Token: 0x04000D94 RID: 3476
		private AssetDirectory AssetDirectory;

		// Token: 0x04000D95 RID: 3477
		private Dictionary<ViewType, GameObject> Containers;

		// Token: 0x04000D96 RID: 3478
		private EntityViewManager Manager;

		// Token: 0x04000D97 RID: 3479
		private Transform UIContainer;

		// Token: 0x04000D98 RID: 3480
		private ViewBoundsMaintainer BoundsMaintainer;

		// Token: 0x04000D99 RID: 3481
		private Bounds UICamBounds;

		// Token: 0x04000D9A RID: 3482
		private IViewRouter ResponseTarget;

		// Token: 0x04000D9B RID: 3483
		private HashSet<ViewIdentifier> SuppressErrors = new HashSet<ViewIdentifier>();

		// Token: 0x04000D9C RID: 3484
		private Queue<LocalViewRouter.CachedBroadcast> CachedBroadcasts;

		// Token: 0x04000D9D RID: 3485
		private Dictionary<ViewIdentifier, UpdateViewPositionData> PositionCache = new Dictionary<ViewIdentifier, UpdateViewPositionData>();

		// Token: 0x02000551 RID: 1361
		private struct CachedBroadcast
		{
			// Token: 0x04000D9E RID: 3486
			public ViewIdentifier View;

			// Token: 0x04000D9F RID: 3487
			public IViewData Data;

			// Token: 0x04000DA0 RID: 3488
			public MessageType Type;

			// Token: 0x04000DA1 RID: 3489
			public int Lifetime;
		}
	}
}
