using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003F1 RID: 1009
	public class PlayerModelWidget : CanvasWidget
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x001338ED File Offset: 0x00131AED
		// (set) Token: 0x06002211 RID: 8721 RVA: 0x001338F5 File Offset: 0x00131AF5
		public CharacterSkinsCache CharacterSkinsCache
		{
			get
			{
				return this.m_characterSkinsCache;
			}
			set
			{
				if (value != null)
				{
					this.m_publicCharacterSkinsCache.Clear();
					this.m_characterSkinsCache = value;
					return;
				}
				this.m_characterSkinsCache = this.m_publicCharacterSkinsCache;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06002212 RID: 8722 RVA: 0x00133919 File Offset: 0x00131B19
		// (set) Token: 0x06002213 RID: 8723 RVA: 0x00133921 File Offset: 0x00131B21
		public PlayerModelWidget.Shot CameraShot { get; set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x0013392A File Offset: 0x00131B2A
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x00133932 File Offset: 0x00131B32
		public int AnimateHeadSeed { get; set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x0013393B File Offset: 0x00131B3B
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x00133943 File Offset: 0x00131B43
		public int AnimateHandsSeed { get; set; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x0013394C File Offset: 0x00131B4C
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x00133954 File Offset: 0x00131B54
		public bool OuterClothing { get; set; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x0013395D File Offset: 0x00131B5D
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x00133965 File Offset: 0x00131B65
		public PlayerClass PlayerClass { get; set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x0013396E File Offset: 0x00131B6E
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x00133976 File Offset: 0x00131B76
		public string CharacterSkinName { get; set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x0013397F File Offset: 0x00131B7F
		// (set) Token: 0x0600221F RID: 8735 RVA: 0x00133987 File Offset: 0x00131B87
		public Texture2D CharacterSkinTexture { get; set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x00133990 File Offset: 0x00131B90
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x00133998 File Offset: 0x00131B98
		public Texture2D OuterClothingTexture { get; set; }

		// Token: 0x06002222 RID: 8738 RVA: 0x001339A4 File Offset: 0x00131BA4
		public PlayerModelWidget()
		{
			this.m_modelWidget = new ModelWidget
			{
				UseAlphaThreshold = true,
				IsPerspective = true
			};
			this.Children.Add(this.m_modelWidget);
			this.IsHitTestVisible = false;
			this.m_publicCharacterSkinsCache = new CharacterSkinsCache();
			this.m_characterSkinsCache = this.m_publicCharacterSkinsCache;
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x00133A00 File Offset: 0x00131C00
		public override void Update()
		{
			if (base.Input.Press != null)
			{
				if (this.m_lastDrag != null)
				{
					this.m_rotation += 0.01f * (base.Input.Press.Value.X - this.m_lastDrag.Value.X);
					this.m_lastDrag = new Vector2?(base.Input.Press.Value);
					base.Input.Clear();
				}
				else if (base.HitTestGlobal(base.Input.Press.Value, null) == this)
				{
					this.m_lastDrag = new Vector2?(base.Input.Press.Value);
				}
			}
			else
			{
				this.m_lastDrag = null;
				this.m_rotation = MathUtils.NormalizeAngle(this.m_rotation);
				if (MathUtils.Abs(this.m_rotation) > 0.01f)
				{
					this.m_rotation *= MathUtils.PowSign(0.1f, Time.FrameDuration);
				}
				else
				{
					this.m_rotation = 0f;
				}
			}
			this.m_modelWidget.ModelMatrix = ((this.m_rotation != 0f) ? Matrix.CreateRotationY(this.m_rotation) : Matrix.Identity);
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x00133B5C File Offset: 0x00131D5C
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			this.m_modelWidget.Model = (this.OuterClothing ? CharacterSkinsManager.GetOuterClothingModel(this.PlayerClass) : CharacterSkinsManager.GetPlayerModel(this.PlayerClass));
			if (this.CameraShot == PlayerModelWidget.Shot.Body)
			{
				this.m_modelWidget.ViewPosition = ((this.PlayerClass == PlayerClass.Male) ? new Vector3(0f, 1.46f, -3.2f) : new Vector3(0f, 1.39f, -3.04f));
				this.m_modelWidget.ViewTarget = ((this.PlayerClass == PlayerClass.Male) ? new Vector3(0f, 0.9f, 0f) : new Vector3(0f, 0.86f, 0f));
				this.m_modelWidget.ViewFov = 0.57f;
			}
			else
			{
				if (this.CameraShot != PlayerModelWidget.Shot.Bust)
				{
					throw new InvalidOperationException("Unknown shot.");
				}
				this.m_modelWidget.ViewPosition = ((this.PlayerClass == PlayerClass.Male) ? new Vector3(0f, 1.5f, -1.05f) : new Vector3(0f, 1.43f, -1f));
				this.m_modelWidget.ViewTarget = ((this.PlayerClass == PlayerClass.Male) ? new Vector3(0f, 1.5f, 0f) : new Vector3(0f, 1.43f, 0f));
				this.m_modelWidget.ViewFov = 0.57f;
			}
			this.m_modelWidget.TextureOverride = (this.OuterClothing ? this.OuterClothingTexture : ((this.CharacterSkinName != null) ? this.CharacterSkinsCache.GetTexture(this.CharacterSkinName) : this.CharacterSkinTexture));
			if (this.AnimateHeadSeed != 0)
			{
				int num = (this.AnimateHeadSeed < 0) ? this.GetHashCode() : this.AnimateHeadSeed;
				float num2 = (float)MathUtils.Remainder(Time.FrameStartTime + 1000.0 * (double)num, 10000.0);
				Vector2 vector = default(Vector2);
				vector.X = MathUtils.Lerp(-0.75f, 0.75f, SimplexNoise.OctavedNoise(num2 + 100f, 0.2f, 1, 2f, 0.5f, false));
				vector.Y = MathUtils.Lerp(-0.5f, 0.5f, SimplexNoise.OctavedNoise(num2 + 200f, 0.17f, 1, 2f, 0.5f, false));
				Matrix value = Matrix.CreateRotationX(vector.Y) * Matrix.CreateRotationZ(vector.X);
				this.m_modelWidget.SetBoneTransform(this.m_modelWidget.Model.FindBone("Head", true).Index, new Matrix?(value));
			}
			if (!this.OuterClothing && this.AnimateHandsSeed != 0)
			{
				int num3 = (this.AnimateHandsSeed < 0) ? this.GetHashCode() : this.AnimateHandsSeed;
				float num4 = (float)MathUtils.Remainder(Time.FrameStartTime + 1000.0 * (double)num3, 10000.0);
				Vector2 vector2 = default(Vector2);
				vector2.X = MathUtils.Lerp(0.2f, 0f, SimplexNoise.OctavedNoise(num4 + 100f, 0.7f, 1, 2f, 0.5f, false));
				vector2.Y = MathUtils.Lerp(-0.3f, 0.3f, SimplexNoise.OctavedNoise(num4 + 200f, 0.7f, 1, 2f, 0.5f, false));
				Vector2 vector3 = default(Vector2);
				vector3.X = MathUtils.Lerp(-0.2f, 0f, SimplexNoise.OctavedNoise(num4 + 300f, 0.7f, 1, 2f, 0.5f, false));
				vector3.Y = MathUtils.Lerp(-0.3f, 0.3f, SimplexNoise.OctavedNoise(num4 + 400f, 0.7f, 1, 2f, 0.5f, false));
				Matrix value2 = Matrix.CreateRotationX(vector2.Y) * Matrix.CreateRotationY(vector2.X);
				Matrix value3 = Matrix.CreateRotationX(vector3.Y) * Matrix.CreateRotationY(vector3.X);
				this.m_modelWidget.SetBoneTransform(this.m_modelWidget.Model.FindBone("Hand1", true).Index, new Matrix?(value2));
				this.m_modelWidget.SetBoneTransform(this.m_modelWidget.Model.FindBone("Hand2", true).Index, new Matrix?(value3));
			}
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x00133FD5 File Offset: 0x001321D5
		public override void UpdateCeases()
		{
			if (base.RootWidget == null)
			{
				if (this.m_publicCharacterSkinsCache.ContainsTexture(this.m_modelWidget.TextureOverride))
				{
					this.m_modelWidget.TextureOverride = null;
				}
				this.m_publicCharacterSkinsCache.Clear();
			}
			base.UpdateCeases();
		}

		// Token: 0x040017A3 RID: 6051
		public ModelWidget m_modelWidget;

		// Token: 0x040017A4 RID: 6052
		public CharacterSkinsCache m_publicCharacterSkinsCache;

		// Token: 0x040017A5 RID: 6053
		public CharacterSkinsCache m_characterSkinsCache;

		// Token: 0x040017A6 RID: 6054
		public Vector2? m_lastDrag;

		// Token: 0x040017A7 RID: 6055
		public float m_rotation;

		// Token: 0x02000728 RID: 1832
		public enum Shot
		{
			// Token: 0x040023ED RID: 9197
			Body,
			// Token: 0x040023EE RID: 9198
			Bust
		}
	}
}
