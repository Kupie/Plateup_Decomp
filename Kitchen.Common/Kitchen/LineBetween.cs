using System;
using Shapes;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000515 RID: 1301
	public class LineBetween : MonoBehaviour, IViewModifier
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x00040C04 File Offset: 0x0003EE04
		private void Update()
		{
			Transform parent = this.Line.transform.parent;
			this.Line.Start = parent.InverseTransformPoint(this.Target1.position);
			this.Line.End = parent.InverseTransformPoint(this.Target2.position);
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x00040C5A File Offset: 0x0003EE5A
		public void UpdateState(ApplianceView.ViewData view_data)
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x04000CF7 RID: 3319
		public Line Line;

		// Token: 0x04000CF8 RID: 3320
		public Transform Target1;

		// Token: 0x04000CF9 RID: 3321
		public Transform Target2;
	}
}
