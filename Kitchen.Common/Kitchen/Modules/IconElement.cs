using System;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x0200061F RID: 1567
	public class IconElement : Element
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x0004F930 File Offset: 0x0004DB30
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds
				{
					center = base.transform.localPosition,
					extents = this.Bounds.extents
				};
			}
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0004F96C File Offset: 0x0004DB6C
		public void Set(string icon, string text)
		{
			if (this.Icon != null)
			{
				this.Icon.gameObject.layer = base.gameObject.layer;
				this.Icon.text = icon;
			}
			if (this.Text != null)
			{
				this.Text.gameObject.layer = base.gameObject.layer;
				this.Text.text = text;
			}
		}

		// Token: 0x04001064 RID: 4196
		[SerializeField]
		private TextMeshPro Icon;

		// Token: 0x04001065 RID: 4197
		[SerializeField]
		private TextMeshPro Text;

		// Token: 0x04001066 RID: 4198
		[SerializeField]
		private Bounds Bounds;
	}
}
