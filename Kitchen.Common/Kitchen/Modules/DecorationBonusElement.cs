using System;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005DC RID: 1500
	public class DecorationBonusElement : Element
	{
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0004A110 File Offset: 0x00048310
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds(base.transform.localPosition, new Vector3(base.transform.localScale.x * this.Background.transform.localScale.x, base.transform.localScale.y * this.Background.transform.localScale.y, 0f));
			}
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0004A184 File Offset: 0x00048384
		public void Set(string label, DecorationType decor, int current, int target)
		{
			bool flag = current >= target;
			this.Label.text = label;
			string text = (flag ? ("<sprite name=\"ready\" tint=1> " + decor.Icon()) : string.Format("{0}/{1} {2}", current, target, decor.Icon()));
			this.Requirements.text = text;
			this.Requirements.color = (flag ? this.Active : this.Inactive);
			this.Label.color = (flag ? Color.white : this.Inactive);
			if (this.Background != null)
			{
				base.MemoryManagerHandle.Register<Material>(this.Background.material).SetColor(DecorationBonusElement.Highlight, flag ? this.Active : this.Inactive);
			}
		}

		// Token: 0x04000F41 RID: 3905
		public MeshRenderer Background;

		// Token: 0x04000F42 RID: 3906
		public TextMeshPro Label;

		// Token: 0x04000F43 RID: 3907
		public TextMeshPro Requirements;

		// Token: 0x04000F44 RID: 3908
		public Color Active;

		// Token: 0x04000F45 RID: 3909
		public Color Inactive;

		// Token: 0x04000F46 RID: 3910
		private static readonly int Highlight = Shader.PropertyToID("_Highlight");
	}
}
