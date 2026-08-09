using System;
using System.Collections.Generic;
using Sirenix.Utilities;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000620 RID: 1568
	public class IconSetElement : Element
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0004F9E3 File Offset: 0x0004DBE3
		public override Bounds BoundingBox
		{
			get
			{
				return this._BoundingBox;
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0004F9EC File Offset: 0x0004DBEC
		public void Clear()
		{
			foreach (IconElement iconElement in this.Icons)
			{
				iconElement.Destroy();
			}
			this.Icons.Clear();
			this._BoundingBox = default(Bounds);
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0004FA54 File Offset: 0x0004DC54
		public void Add(string icon, string description)
		{
			IconElement iconElement = global::UnityEngine.Object.Instantiate<IconElement>(this.Template, Vector3.zero, Quaternion.identity, base.transform);
			iconElement.transform.localRotation = Quaternion.identity;
			iconElement.gameObject.layer = base.gameObject.layer;
			iconElement.Set(icon, description);
			Vector3 vector = Vector3.zero;
			if (this.BoundingBox.size.sqrMagnitude > 0.01f)
			{
				vector += this.BoundingBox.center + new Vector3(this.BoundingBox.extents.x * this.Direction.x, this.BoundingBox.extents.y * this.Direction.y, 0f);
				vector += ((vector.sqrMagnitude > 0f) ? (vector.normalized * this.Padding) : Vector3.zero);
				vector += new Vector3(iconElement.BoundingBox.extents.x * this.Direction.x, iconElement.BoundingBox.extents.y * this.Direction.y, 0f);
			}
			iconElement.transform.localPosition = vector;
			if (this.Icons.IsNullOrEmpty<IconElement>())
			{
				this._BoundingBox = iconElement.BoundingBox;
			}
			this.Icons.Add(iconElement);
			this._BoundingBox.Encapsulate(iconElement.BoundingBox);
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0004FBF4 File Offset: 0x0004DDF4
		public void Centre()
		{
			Vector3 center = this._BoundingBox.center;
			foreach (IconElement iconElement in this.Icons)
			{
				iconElement.transform.localPosition -= center;
			}
		}

		// Token: 0x04001067 RID: 4199
		[SerializeField]
		private IconElement Template;

		// Token: 0x04001068 RID: 4200
		[SerializeField]
		private Vector2 Direction;

		// Token: 0x04001069 RID: 4201
		[SerializeField]
		private float Padding;

		// Token: 0x0400106A RID: 4202
		private Bounds _BoundingBox;

		// Token: 0x0400106B RID: 4203
		private readonly List<IconElement> Icons = new List<IconElement>();
	}
}
