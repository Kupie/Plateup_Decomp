using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000180 RID: 384
	public class SnapToCorner : MonoBehaviour
	{
		// Token: 0x060004F2 RID: 1266 RVA: 0x00014780 File Offset: 0x00012980
		private void Update()
		{
			if (Session.GameCreator == null || Session.GameCreator.UICamera == null)
			{
				return;
			}
			base.transform.localPosition = ViewHelpers.ScaleToBounds(ViewHelpers.GetOrthoCameraBounds(Session.GameCreator.UICamera), this.ScreenSpacePosition);
		}

		// Token: 0x04000430 RID: 1072
		public Vector2 ScreenSpacePosition;
	}
}
