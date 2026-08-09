using System;
using Kitchen.Modules;
using KitchenData;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200059E RID: 1438
	public class GenericObjectView : MonoBehaviour, IObjectView
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x00047DB3 File Offset: 0x00045FB3
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x00047DBC File Offset: 0x00045FBC
		private ComponentCache Cache
		{
			get
			{
				ComponentCache componentCache;
				if ((componentCache = this._Cache) == null)
				{
					componentCache = (this._Cache = new ComponentCache(base.transform));
				}
				return componentCache;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x00010978 File Offset: 0x0000EB78
		protected GlobalLocalisation Localisation
		{
			get
			{
				return GameData.Main.GlobalLocalisation;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x00047DE7 File Offset: 0x00045FE7
		protected float DeltaTime
		{
			get
			{
				return Time.deltaTime;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x00047DEE File Offset: 0x00045FEE
		protected float RealDeltaTime
		{
			get
			{
				return Time.unscaledDeltaTime;
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x00047DF5 File Offset: 0x00045FF5
		public virtual void Initialise()
		{
			this.DefaultTransform = base.transform.parent;
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x00047E08 File Offset: 0x00046008
		protected virtual void OnDestroy()
		{
			this.DisposeDisposables();
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x00047E10 File Offset: 0x00046010
		public virtual void Remove()
		{
			try
			{
				if (!(base.gameObject == null))
				{
					if (this.HeldItemPosition)
					{
						foreach (object obj in this.HeldItemPosition.transform)
						{
							IObjectView component = ((Transform)obj).GetComponent<IObjectView>();
							if (component != null)
							{
								component.ParentDestroyed();
							}
						}
					}
					if (PlatformSettings.IsEditor)
					{
						global::UnityEngine.Object.DestroyImmediate(base.gameObject);
					}
					else
					{
						global::UnityEngine.Object.Destroy(base.gameObject);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle MemoryManagerHandle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x00047EC4 File Offset: 0x000460C4
		protected void DisposeDisposables()
		{
			this.MemoryManagerHandle.Dispose();
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x00047EE0 File Offset: 0x000460E0
		public T RegisterDisposable<T>(T d) where T : global::UnityEngine.Object
		{
			bool flag;
			this.MemoryManagerHandle.Register<T>(d, out flag);
			return d;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x00047F00 File Offset: 0x00046100
		public virtual void SetHeldItem(IObjectView held_item, int storage_index, bool is_tool)
		{
			if (storage_index < 0 && held_item != this.CurrentlyHeldItem)
			{
				if ((MonoBehaviour)this.CurrentlyHeldItem != null && this.CurrentlyHeldItem.GameObject.transform.parent == this.HeldItemPosition)
				{
					this.CurrentlyHeldItem.ParentDestroyed();
				}
				if (held_item != null)
				{
					held_item.SetParent(this.HeldItemPosition, true);
				}
				this.CurrentlyHeldItem = held_item;
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x00047F71 File Offset: 0x00046171
		public virtual void ParentDestroyed()
		{
			this.SetParent(this.DefaultTransform, false);
			base.transform.localPosition = new Vector3(0f, -100f, 0f);
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x00047FA0 File Offset: 0x000461A0
		public virtual void SetParent(Transform new_parent, bool set_active = true)
		{
			Transform transform = base.transform;
			transform.parent = new_parent;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			base.gameObject.SetActive(set_active && new_parent);
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00047FF1 File Offset: 0x000461F1
		protected virtual Interpolator<Vector3> PositionInterpolator { get; } = new InstantInterpolator<Vector3>(default(Vector3Interpolator));

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x00047FF9 File Offset: 0x000461F9
		protected virtual Interpolator<Quaternion> RotationInterpolator { get; } = new InstantInterpolator<Quaternion>(default(QuaternionInterpolator));

		// Token: 0x06001140 RID: 4416 RVA: 0x00048004 File Offset: 0x00046204
		public virtual void SetPosition(UpdateViewPositionData pos)
		{
			bool force = pos.Force;
			this.PositionInterpolator.Report(pos.Position, pos.GameTime, force);
			this.RotationInterpolator.Report(pos.Rotation, pos.GameTime, force);
			this.UpdatePosition();
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x00048058 File Offset: 0x00046258
		public virtual void PerformUpdate()
		{
			this.UpdatePosition();
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00048060 File Offset: 0x00046260
		protected virtual void UpdatePosition()
		{
			if (this == null)
			{
				return;
			}
			Transform transform = base.transform;
			if (this.PositionInterpolator != null)
			{
				transform.localPosition = this.PositionInterpolator.GetUpdate(transform.localPosition);
			}
			if (this.RotationInterpolator != null)
			{
				transform.localRotation = this.RotationInterpolator.GetUpdate(transform.localRotation);
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000480BC File Offset: 0x000462BC
		public virtual CPosition GetPosition()
		{
			if (this == null)
			{
				return new CPosition
				{
					Position = Vector3.zero,
					Rotation = Quaternion.identity
				};
			}
			Transform transform = base.transform;
			return new CPosition
			{
				Position = transform.localPosition,
				Rotation = transform.localRotation
			};
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00048128 File Offset: 0x00046328
		protected void PurgeComponentCache()
		{
			this.Cache.Clear();
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x00048135 File Offset: 0x00046335
		public virtual T GetSubView<T>(bool skip_null_cache = false) where T : MonoBehaviour
		{
			return this.Cache.Get<T>(skip_null_cache);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x00048143 File Offset: 0x00046343
		protected Transform AddContainer(Vector3 v3 = default(Vector3))
		{
			Transform transform = new GameObject().transform;
			transform.parent = base.transform;
			transform.Reset();
			transform.localPosition = v3;
			return transform;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00048168 File Offset: 0x00046368
		protected virtual T Add<T>(Transform t = null) where T : Element
		{
			return ModuleDirectory.Add<T>((t == null) ? base.transform : t, default(Vector2));
		}

		// Token: 0x04000EBE RID: 3774
		public Transform HeldItemPosition;

		// Token: 0x04000EBF RID: 3775
		protected Transform DefaultTransform;

		// Token: 0x04000EC0 RID: 3776
		private ComponentCache _Cache;

		// Token: 0x04000EC1 RID: 3777
		private IObjectView CurrentlyHeldItem;
	}
}
