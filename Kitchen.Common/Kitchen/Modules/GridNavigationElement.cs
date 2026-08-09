using System;
using Controllers;
using KitchenData;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000604 RID: 1540
	public class GridNavigationElement : MouseElement, IActivateModule
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060012B2 RID: 4786 RVA: 0x0004D00C File Offset: 0x0004B20C
		// (remove) Token: 0x060012B3 RID: 4787 RVA: 0x0004D044 File Offset: 0x0004B244
		public event Action OnActivate = delegate
		{
		};

		// Token: 0x060012B4 RID: 4788 RVA: 0x0004D07C File Offset: 0x0004B27C
		private void OnEnable()
		{
			this.ImageMaterial = base.MemoryManagerHandle.Register<Material>(this.Image.material);
			this.ImageMaterial2 = base.MemoryManagerHandle.Register<Material>(this.Image2.material);
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0004D0C8 File Offset: 0x0004B2C8
		public void SetCosmetic(PlayerCosmetic cosmetic)
		{
			this.CurrentCosmetic = cosmetic;
			base.StartCoroutine(Request.Snapshot(cosmetic.ID, delegate
			{
				Texture2D cosmeticSnapshot = PrefabSnapshot.GetCosmeticSnapshot(cosmetic, 512, 512);
				this.ImageMaterial.SetTexture(GridNavigationElement.ImageProperty, cosmeticSnapshot);
				this.ImageMaterial2.SetTexture(GridNavigationElement.ImageProperty, cosmeticSnapshot);
			}));
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0004D118 File Offset: 0x0004B318
		public override void SetSelectable(bool selectable, bool keep_full_alpha = false)
		{
			base.SetSelectable(selectable, keep_full_alpha);
			this.ImageMaterial.SetFloat(GridNavigationElement.Alpha, (keep_full_alpha || this.IsSelectable) ? 1f : 0.2f);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0004D149 File Offset: 0x0004B349
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnActivate();
				return true;
			}
			return false;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0004D162 File Offset: 0x0004B362
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.BackingBorder.Width, this.BackingBorder.Height, 0f));
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0004D194 File Offset: 0x0004B394
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			this.OnActivate();
		}

		// Token: 0x04000FE9 RID: 4073
		[SerializeField]
		[Header("Configuration")]
		protected Rectangle BackingBorder;

		// Token: 0x04000FEA RID: 4074
		[SerializeField]
		protected Rectangle MouseBackingBorder;

		// Token: 0x04000FEB RID: 4075
		[SerializeField]
		protected Renderer Image;

		// Token: 0x04000FEC RID: 4076
		[SerializeField]
		protected Renderer Image2;

		// Token: 0x04000FED RID: 4077
		[Header("State")]
		private Material ImageMaterial;

		// Token: 0x04000FEE RID: 4078
		private Material ImageMaterial2;

		// Token: 0x04000FEF RID: 4079
		private PlayerCosmetic CurrentCosmetic;

		// Token: 0x04000FF0 RID: 4080
		private static readonly int Alpha = Shader.PropertyToID("_Alpha");

		// Token: 0x04000FF1 RID: 4081
		private static readonly int ImageProperty = Shader.PropertyToID("_Image");
	}
}
