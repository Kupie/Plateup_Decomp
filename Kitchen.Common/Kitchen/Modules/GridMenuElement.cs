using System;
using System.Collections.Generic;
using Controllers;
using KitchenData;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005FF RID: 1535
	public class GridMenuElement : MouseElement, IActivateModule
	{
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06001299 RID: 4761 RVA: 0x0004C8B0 File Offset: 0x0004AAB0
		// (remove) Token: 0x0600129A RID: 4762 RVA: 0x0004C8E8 File Offset: 0x0004AAE8
		public event Action OnActivate = delegate
		{
		};

		// Token: 0x0600129B RID: 4763 RVA: 0x0004C920 File Offset: 0x0004AB20
		private void OnEnable()
		{
			if (this.CosmeticRenderers == null)
			{
				this.CosmeticRenderers = new List<Renderer>();
			}
			if (this.CosmeticRenderers.Count > 0)
			{
				this.CosmeticMaterial = base.MemoryManagerHandle.Register<Material>(this.CosmeticRenderers[0].material);
				foreach (Renderer renderer in this.CosmeticRenderers)
				{
					renderer.sharedMaterial = this.CosmeticMaterial;
				}
			}
			if (this.IconRenderers == null)
			{
				this.IconRenderers = new List<Renderer>();
			}
			if (this.IconRenderers.Count > 0)
			{
				this.IconMaterial = base.MemoryManagerHandle.Register<Material>(this.IconRenderers[0].material);
				foreach (Renderer renderer2 in this.IconRenderers)
				{
					renderer2.sharedMaterial = this.IconMaterial;
				}
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x0004CA48 File Offset: 0x0004AC48
		public void Set(Texture2D texture)
		{
			this.BackButton.SetActive(false);
			this.NextButton.SetActive(false);
			foreach (Renderer renderer in this.CosmeticRenderers)
			{
				renderer.enabled = false;
			}
			foreach (Renderer renderer2 in this.IconRenderers)
			{
				renderer2.enabled = true;
			}
			this.IconMaterial.SetTexture(GridMenuElement.ImageProperty, texture);
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x0004CB04 File Offset: 0x0004AD04
		public void Set(PlayerCosmetic cosmetic)
		{
			this.BackButton.SetActive(false);
			this.NextButton.SetActive(false);
			foreach (Renderer renderer in this.CosmeticRenderers)
			{
				renderer.enabled = true;
			}
			foreach (Renderer renderer2 in this.IconRenderers)
			{
				renderer2.enabled = false;
			}
			base.StartCoroutine(Request.Snapshot(cosmetic.ID, delegate
			{
				Texture2D cosmeticSnapshot = PrefabSnapshot.GetCosmeticSnapshot(cosmetic, 512, 512);
				this.CosmeticMaterial.SetTexture(GridMenuElement.ImageProperty, cosmeticSnapshot);
			}));
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x0004CBE4 File Offset: 0x0004ADE4
		public void Set(IGridItem item)
		{
			this.BackButton.SetActive(false);
			this.NextButton.SetActive(false);
			foreach (Renderer renderer in this.CosmeticRenderers)
			{
				renderer.enabled = true;
			}
			foreach (Renderer renderer2 in this.IconRenderers)
			{
				renderer2.enabled = false;
			}
			if (item.SnapshotKey == 0)
			{
				this.CosmeticMaterial.SetTexture(GridMenuElement.ImageProperty, item.GetSnapshot());
				return;
			}
			base.StartCoroutine(Request.Snapshot(item.SnapshotKey, delegate
			{
				Texture2D snapshot = item.GetSnapshot();
				this.CosmeticMaterial.SetTexture(GridMenuElement.ImageProperty, snapshot);
			}));
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x0004CCF0 File Offset: 0x0004AEF0
		public virtual void SetAsBack()
		{
			this.BackButton.SetActive(true);
			this.NextButton.SetActive(false);
			foreach (Renderer renderer in this.CosmeticRenderers)
			{
				renderer.enabled = false;
			}
			foreach (Renderer renderer2 in this.IconRenderers)
			{
				renderer2.enabled = false;
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0004CD9C File Offset: 0x0004AF9C
		public virtual void SetAsNext()
		{
			this.NextButton.SetActive(true);
			this.BackButton.SetActive(false);
			foreach (Renderer renderer in this.CosmeticRenderers)
			{
				renderer.enabled = false;
			}
			foreach (Renderer renderer2 in this.IconRenderers)
			{
				renderer2.enabled = false;
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x0004CE48 File Offset: 0x0004B048
		public override void SetSelectable(bool selectable, bool keep_full_alpha = false)
		{
			base.SetSelectable(selectable, keep_full_alpha);
			this.CosmeticMaterial.SetFloat(GridMenuElement.Alpha, (keep_full_alpha || this.IsSelectable) ? 1f : 0.2f);
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x0004CE79 File Offset: 0x0004B079
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnActivate();
				return true;
			}
			return false;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0004CE92 File Offset: 0x0004B092
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.BackingBorder.Width, this.BackingBorder.Height, 0f));
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x0004CEC4 File Offset: 0x0004B0C4
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			this.OnActivate();
		}

		// Token: 0x04000FD7 RID: 4055
		[Header("Configuration")]
		[SerializeField]
		protected Rectangle BackingBorder;

		// Token: 0x04000FD8 RID: 4056
		[SerializeField]
		protected Rectangle MouseBackingBorder;

		// Token: 0x04000FD9 RID: 4057
		[SerializeField]
		protected List<Renderer> CosmeticRenderers;

		// Token: 0x04000FDA RID: 4058
		[SerializeField]
		protected List<Renderer> IconRenderers;

		// Token: 0x04000FDB RID: 4059
		[SerializeField]
		protected GameObject BackButton;

		// Token: 0x04000FDC RID: 4060
		[SerializeField]
		protected GameObject NextButton;

		// Token: 0x04000FDD RID: 4061
		[Header("State")]
		private Material CosmeticMaterial;

		// Token: 0x04000FDE RID: 4062
		private Material IconMaterial;

		// Token: 0x04000FDF RID: 4063
		private static readonly int Alpha = Shader.PropertyToID("_Alpha");

		// Token: 0x04000FE0 RID: 4064
		private static readonly int ImageProperty = Shader.PropertyToID("_Image");
	}
}
