using System;
using Shapes;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000603 RID: 1539
	public class GridMenuMiniElement : GridMenuElement
	{
		// Token: 0x060012AE RID: 4782 RVA: 0x0004CFB3 File Offset: 0x0004B1B3
		public void Set(Color colour)
		{
			this.BackButton.SetActive(false);
			this.Colour.enabled = true;
			this.Colour.Color = colour;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x0004CFD9 File Offset: 0x0004B1D9
		public override void SetAsBack()
		{
			base.SetAsBack();
			this.Colour.enabled = false;
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x0004CFED File Offset: 0x0004B1ED
		public override void SetAsNext()
		{
			base.SetAsNext();
			this.Colour.enabled = false;
		}

		// Token: 0x04000FE8 RID: 4072
		[SerializeField]
		[Header("Configuration")]
		protected Rectangle Colour;
	}
}
