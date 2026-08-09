using System;
using Kitchen.Modules;
using KitchenData;
using TMPro;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000188 RID: 392
	public class MiniUnlockCardElement : Element
	{
		// Token: 0x06000518 RID: 1304 RVA: 0x00015394 File Offset: 0x00013594
		private void OnEnable()
		{
			if (this.DefaultUnlock != null)
			{
				this.SetUnlock(this.DefaultUnlock.ID);
				this.SetUIMode(false);
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000153BC File Offset: 0x000135BC
		public void SetUIMode(bool is_ui_mode)
		{
			base.gameObject.SetLayer(LayerMask.NameToLayer(is_ui_mode ? "UI" : "Default"));
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000153E0 File Offset: 0x000135E0
		public void SetUnlock(int unlock)
		{
			Unlock unlock2;
			if (!GameData.Main.TryGet<Unlock>(unlock, out unlock2, false))
			{
				Debug.LogError(string.Format("Tried to draw a card for {0}", unlock));
				return;
			}
			ICard card = unlock2;
			if (card != null)
			{
				this.SetUnlock(card);
				return;
			}
			Debug.LogError(string.Format("Tried to draw a card for {0} ({1})", unlock2.name, unlock2.ID));
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00015440 File Offset: 0x00013640
		public void SetUnlock(ICard unlock)
		{
			if (unlock == null)
			{
				this.Description.text = "";
				return;
			}
			this.Description.text = unlock.Icon;
			base.MemoryManagerHandle.Register<Material>(this.Card.material).SetColor(MiniUnlockCardElement.TitleParameter, unlock.Colour);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001549B File Offset: 0x0001369B
		public void SetText(string text)
		{
			this.Description.text = text ?? "";
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x000154B4 File Offset: 0x000136B4
		public override Bounds BoundingBox
		{
			get
			{
				Vector3 vector = this.Card.bounds.size.XZY();
				return new Bounds(base.transform.localPosition + new Vector3(0f, vector.y / 2f, 0f), vector);
			}
		}

		// Token: 0x04000463 RID: 1123
		public Unlock DefaultUnlock;

		// Token: 0x04000464 RID: 1124
		public TextMeshPro Description;

		// Token: 0x04000465 RID: 1125
		public Renderer Card;

		// Token: 0x04000466 RID: 1126
		private static readonly int TitleParameter = Shader.PropertyToID("_Title");
	}
}
