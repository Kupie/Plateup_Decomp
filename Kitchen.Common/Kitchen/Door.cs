using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020002F5 RID: 757
	public struct Door
	{
		// Token: 0x06000939 RID: 2361 RVA: 0x000278CC File Offset: 0x00025ACC
		public void Update(bool is_door, bool force = false)
		{
			if (is_door && this.DoorController != null)
			{
				this.DoorController.ResetAngle();
			}
			this.DoorGameObject.SetActive(is_door);
			this.HatchGameObject.SetActive(!is_door);
			this.IsCurrentlyDisabled = !is_door;
		}

		// Token: 0x040007F5 RID: 2037
		public Vector3 Tile1;

		// Token: 0x040007F6 RID: 2038
		public Vector3 Tile2;

		// Token: 0x040007F7 RID: 2039
		public GameObject DoorGameObject;

		// Token: 0x040007F8 RID: 2040
		public GameObject HatchGameObject;

		// Token: 0x040007F9 RID: 2041
		public DoorController DoorController;

		// Token: 0x040007FA RID: 2042
		public bool MoveAtNight;

		// Token: 0x040007FB RID: 2043
		public bool IsCurrentlyDisabled;
	}
}
