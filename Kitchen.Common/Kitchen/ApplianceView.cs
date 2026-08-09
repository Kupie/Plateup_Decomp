using System;
using KitchenData;
using MessagePack;
using UnityEngine;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public class ApplianceView : UpdatableObjectView<ApplianceView.ViewData>
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00006BDB File Offset: 0x00004DDB
		public override void Initialise()
		{
			base.Initialise();
			this.MeshRenderers = base.GetComponentsInChildren<MeshRenderer>();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006BF0 File Offset: 0x00004DF0
		public override void Remove()
		{
			if (base.gameObject == null)
			{
				return;
			}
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
			this.IsBeingDestroyed = true;
			if (this.Animator != null)
			{
				this.Animator.Play(this.ExitAnimation.ToString());
				this.Animator.Update(0f);
				return;
			}
			global::UnityEngine.Object.Destroy(base.GameObject);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006CC0 File Offset: 0x00004EC0
		public override void SetPosition(UpdateViewPositionData pos)
		{
			if (!this.SkipRotationAnimation && pos.Rotation.IsChangedFrom(base.transform.localRotation) && this.Animator.GetCurrentAnimatorStateInfo(0).IsName("Neutral"))
			{
				this.Animator.Play("Rotate");
				this.Animator.Update(0f);
			}
			base.SetPosition(pos);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00006D30 File Offset: 0x00004F30
		private void Update()
		{
			if (this.Animator.GetCurrentAnimatorStateInfo(0).IsName("DestroyObject"))
			{
				base.Remove();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006D60 File Offset: 0x00004F60
		protected override void UpdateData(ApplianceView.ViewData view_data)
		{
			ApplianceView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.InteractTarget != data.InteractTarget)
			{
				foreach (MeshRenderer meshRenderer in this.MeshRenderers)
				{
					if (!(meshRenderer == null))
					{
						foreach (Material material in meshRenderer.materials)
						{
							if (material.shader == this.HighlightableShader)
							{
								base.RegisterDisposable<Material>(material);
								material.SetFloat("_Highlight", (float)(this.Data.InteractTarget ? 1 : 0));
							}
						}
					}
				}
			}
			if (this.Data.IsOnFire != data.IsOnFire)
			{
				if (this.Data.IsOnFire && !this.Fire.gameObject.activeSelf)
				{
					this.Fire.gameObject.SetActive(true);
				}
				this.Fire.SetFloat("Active", (float)(this.Data.IsOnFire ? 1 : 0));
			}
			if (this.Data.ApplianceID != data.ApplianceID)
			{
				if (this.Prefab != null)
				{
					global::UnityEngine.Object.Destroy(this.Prefab);
				}
				Appliance appliance;
				if (!GameData.Main.TryGet<Appliance>(this.Data.ApplianceID, out appliance, true))
				{
					return;
				}
				this.SkipRotationAnimation = appliance.SkipRotationAnimation;
				GameObject gameObject = GameData.Main.GetPrefab(this.Data.ApplianceID);
				Decor decor;
				if (this.Data.DrawUsing != 0 && GameData.Main.TryGet<Decor>(this.Data.DrawUsing, out decor, false))
				{
					gameObject = GameData.Main.DecoratorPrefabView.GetPrefab(decor);
				}
				this.Prefab = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.Container);
				this.Prefab.transform.localPosition = Vector3.zero;
				this.Prefab.transform.localScale = Vector3.one;
				this.Prefab.transform.localRotation = Quaternion.identity;
				HoldPointContainer holdPointContainer = this.Prefab.GetComponent<HoldPointContainer>();
				if (holdPointContainer == null)
				{
					holdPointContainer = this.Prefab.GetComponentInChildren<HoldPointContainer>();
				}
				if (holdPointContainer != null)
				{
					this.HeldItemPosition = holdPointContainer.HoldPoint;
				}
				this.MeshRenderers = this.Prefab.GetComponentsInChildren<MeshRenderer>();
				base.PurgeComponentCache();
				this.ViewModifiers = this.Prefab.GetComponentsInChildren<IViewModifier>(true);
				this.ExitAnimation = appliance.ExitAnimation;
				this.Animator.Play(appliance.EntryAnimation.ToString());
				this.Animator.Update(0f);
			}
			IViewModifier[] viewModifiers = this.ViewModifiers;
			for (int i = 0; i < viewModifiers.Length; i++)
			{
				viewModifiers[i].UpdateState(view_data);
			}
			if (this.Data.Broken != data.Broken)
			{
				this.BrokenIcon.SetActive(this.Data.Broken);
			}
			if (this.Data.MarkedForDeletion != data.MarkedForDeletion)
			{
				this.DeletionIcon.SetActive(this.Data.MarkedForDeletion);
			}
		}

		// Token: 0x04000137 RID: 311
		[Header("Configuration")]
		[SerializeField]
		private bool SkipRotationAnimation;

		// Token: 0x04000138 RID: 312
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000139 RID: 313
		[SerializeField]
		private Transform Container;

		// Token: 0x0400013A RID: 314
		[SerializeField]
		private GameObject BrokenIcon;

		// Token: 0x0400013B RID: 315
		[SerializeField]
		private GameObject DeletionIcon;

		// Token: 0x0400013C RID: 316
		[SerializeField]
		private VisualEffect Fire;

		// Token: 0x0400013D RID: 317
		[SerializeField]
		private Shader HighlightableShader;

		// Token: 0x0400013E RID: 318
		[Header("State")]
		public bool IsBeingDestroyed;

		// Token: 0x0400013F RID: 319
		private MeshRenderer[] MeshRenderers;

		// Token: 0x04000140 RID: 320
		private ExitAnimation ExitAnimation;

		// Token: 0x04000141 RID: 321
		private GameObject Prefab;

		// Token: 0x04000142 RID: 322
		private IViewModifier[] ViewModifiers = Array.Empty<IViewModifier>();

		// Token: 0x04000143 RID: 323
		private ApplianceView.ViewData Data;

		// Token: 0x0200009B RID: 155
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceView.ViewData>
		{
			// Token: 0x06000174 RID: 372 RVA: 0x00007090 File Offset: 0x00005290
			public bool IsChangedFrom(ApplianceView.ViewData other)
			{
				return other.ApplianceID != this.ApplianceID || other.Broken != this.Broken || other.InteractTarget != this.InteractTarget || other.DrawUsing != this.DrawUsing || other.IsOnFire != this.IsOnFire || other.MarkedForDeletion != this.MarkedForDeletion;
			}

			// Token: 0x04000144 RID: 324
			[Key(0)]
			public int ApplianceID;

			// Token: 0x04000145 RID: 325
			[Key(1)]
			public bool Broken;

			// Token: 0x04000146 RID: 326
			[Key(2)]
			public bool InteractTarget;

			// Token: 0x04000147 RID: 327
			[Key(3)]
			public int DrawUsing;

			// Token: 0x04000148 RID: 328
			[Key(4)]
			public bool MarkedForDeletion;

			// Token: 0x04000149 RID: 329
			[Key(5)]
			public bool IsOnFire;
		}
	}
}
