using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200060F RID: 1551
	public class PanelElement : Element
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0004DBA8 File Offset: 0x0004BDA8
		public override Bounds BoundingBox
		{
			get
			{
				if (this.Target == null)
				{
					return default(Bounds);
				}
				Bounds boundingBox = this.Target.BoundingBox;
				boundingBox.Expand(this.Padding);
				boundingBox.size += new Vector3(0f, 0.1f, 0f);
				return boundingBox;
			}
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x0004DC08 File Offset: 0x0004BE08
		public InputPromptElement AddPrompt()
		{
			InputPromptElement inputPromptElement = base.Add<InputPromptElement>();
			this.PositionPrompt(inputPromptElement);
			return inputPromptElement;
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x0004DC24 File Offset: 0x0004BE24
		protected void PositionPrompt(InputPromptElement prompt)
		{
			if (prompt == null)
			{
				return;
			}
			Vector3 localScale = this.PanelBacking.transform.localScale;
			float num = ((localScale.y < 1f) ? 0.3f : 0.15f);
			prompt.Position = this.PanelBacking.transform.localPosition + new Vector2(localScale.x / 2f - 0.25f, -localScale.y / 2f + num);
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x0004DCAC File Offset: 0x0004BEAC
		public void SetColour(Color col)
		{
			base.MemoryManagerHandle.Register<Material>(this.PanelBacking.material).SetColor("_Highlight", col);
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x0004DCDD File Offset: 0x0004BEDD
		public void SetColour(int player)
		{
			this.SetColour(Players.Main.Get(player).Profile.Colour);
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x0004DCFC File Offset: 0x0004BEFC
		public void SetTarget(IModule target)
		{
			if (target == null)
			{
				base.gameObject.SetActive(false);
				return;
			}
			base.gameObject.SetActive(true);
			this.Target = target;
			Bounds boundingBox = this.BoundingBox;
			Transform transform = this.PanelBacking.transform;
			transform.localScale = new Vector3(boundingBox.size.x, boundingBox.size.y, 1f);
			transform.localPosition = boundingBox.center;
		}

		// Token: 0x04001019 RID: 4121
		[SerializeField]
		private Renderer PanelBacking;

		// Token: 0x0400101A RID: 4122
		public float Padding;

		// Token: 0x0400101B RID: 4123
		public IModule Target;
	}
}
