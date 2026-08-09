using System;
using Controllers;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005FA RID: 1530
	public class ColourSelectorElement : MouseElement, IActivateModule
	{
		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600127E RID: 4734 RVA: 0x0004C494 File Offset: 0x0004A694
		// (remove) Token: 0x0600127F RID: 4735 RVA: 0x0004C4CC File Offset: 0x0004A6CC
		public event Action OnActivate = delegate
		{
		};

		// Token: 0x06001280 RID: 4736 RVA: 0x0004C501 File Offset: 0x0004A701
		public void SetColour(Color colour)
		{
			this.ColourElement.Color = colour;
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0004C50F File Offset: 0x0004A70F
		public override bool HandleInteraction(InputState state)
		{
			if (state.MenuSelect == ButtonState.Pressed)
			{
				this.OnActivate();
				return true;
			}
			return false;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0004C528 File Offset: 0x0004A728
		public virtual ColourSelectorElement SetSize(float width, float height)
		{
			this.BackingBorder.Width = width;
			this.BackingBorder.Height = height;
			this.MouseBackingBorder.Width = width;
			this.MouseBackingBorder.Height = height;
			return this;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x0004C55B File Offset: 0x0004A75B
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(this.BackingBorder.Width, this.BackingBorder.Height, 0f));
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0004C58D File Offset: 0x0004A78D
		public override void OnMouseUIUp(Vector3 position)
		{
			if (!this.IsSelectable || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			base.OnMouseUIUp(position);
			this.OnActivate();
		}

		// Token: 0x04000FC2 RID: 4034
		[SerializeField]
		[Header("Configuration")]
		protected Rectangle ColourElement;

		// Token: 0x04000FC3 RID: 4035
		[SerializeField]
		protected Rectangle BackingBorder;

		// Token: 0x04000FC4 RID: 4036
		[SerializeField]
		protected Rectangle MouseBackingBorder;

		// Token: 0x04000FC5 RID: 4037
		[Header("State")]
		private Color CurrentColour;
	}
}
