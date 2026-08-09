using System;
using Controllers;
using KitchenData;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005FC RID: 1532
	public class CosmeticSelectorElement : MouseElement, IActivateModule
	{
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001289 RID: 4745 RVA: 0x0004C5F0 File Offset: 0x0004A7F0
		// (remove) Token: 0x0600128A RID: 4746 RVA: 0x0004C628 File Offset: 0x0004A828
		public event Action OnActivate = delegate
		{
		};

		// Token: 0x0600128B RID: 4747 RVA: 0x0004C660 File Offset: 0x0004A860
		private void OnEnable()
		{
			this.ImageMaterial = base.MemoryManagerHandle.Register<Material>(this.Image.material);
			this.ImageMaterial2 = base.MemoryManagerHandle.Register<Material>(this.Image2.material);
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0004C6AC File Offset: 0x0004A8AC
		public void SetCosmetic(PlayerCosmetic cosmetic)
		{
			this.CurrentCosmetic = cosmetic;
			base.StartCoroutine(Request.Snapshot(cosmetic.ID, delegate
			{
				Texture2D cosmeticSnapshot = PrefabSnapshot.GetCosmeticSnapshot(cosmetic, 512, 512);
				this.ImageMaterial.SetTexture(CosmeticSelectorElement.ImageProperty, cosmeticSnapshot);
				this.ImageMaterial2.SetTexture(CosmeticSelectorElement.ImageProperty, cosmeticSnapshot);
			}));
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0004C6FC File Offset: 0x0004A8FC
		public override void SetSelectable(bool selectable, bool keep_full_alpha = false)
		{
			base.SetSelectable(selectable, keep_full_alpha);
			this.ImageMaterial.SetFloat(CosmeticSelectorElement.Alpha, (keep_full_alpha || this.IsSelectable) ? 1f : 0.2f);
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x0004C72D File Offset: 0x0004A92D
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnActivate();
				return true;
			}
			return false;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x0004C748 File Offset: 0x0004A948
		public virtual CosmeticSelectorElement SetSize(float width, float height)
		{
			this.BackingBorder.Width = width;
			this.BackingBorder.Height = height;
			this.MouseBackingBorder.Width = width;
			this.MouseBackingBorder.Height = height;
			this.Image.GetComponent<Transform>().localScale = new Vector3(width, height - 0.05f, 1f);
			return this;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0004C7A8 File Offset: 0x0004A9A8
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.BackingBorder.Width, this.BackingBorder.Height, 0f));
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x0004C7DA File Offset: 0x0004A9DA
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			this.OnActivate();
		}

		// Token: 0x04000FC9 RID: 4041
		[Header("Configuration")]
		[SerializeField]
		protected Rectangle BackingBorder;

		// Token: 0x04000FCA RID: 4042
		[SerializeField]
		protected Rectangle MouseBackingBorder;

		// Token: 0x04000FCB RID: 4043
		[SerializeField]
		protected Renderer Image;

		// Token: 0x04000FCC RID: 4044
		[SerializeField]
		protected Renderer Image2;

		// Token: 0x04000FCD RID: 4045
		[Header("State")]
		private Material ImageMaterial;

		// Token: 0x04000FCE RID: 4046
		private Material ImageMaterial2;

		// Token: 0x04000FCF RID: 4047
		private PlayerCosmetic CurrentCosmetic;

		// Token: 0x04000FD0 RID: 4048
		private static readonly int Alpha = Shader.PropertyToID("_Alpha");

		// Token: 0x04000FD1 RID: 4049
		private static readonly int ImageProperty = Shader.PropertyToID("_Image");
	}
}
