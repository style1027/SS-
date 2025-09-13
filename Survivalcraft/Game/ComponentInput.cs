using System;
using Engine;
using Engine.Input;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200023D RID: 573
	public class ComponentInput : Component, IUpdateable
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x000BD79A File Offset: 0x000BB99A
		public PlayerInput PlayerInput
		{
			get
			{
				return this.m_playerInput;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06001375 RID: 4981 RVA: 0x000BD7A2 File Offset: 0x000BB9A2
		// (set) Token: 0x06001376 RID: 4982 RVA: 0x000BD7AA File Offset: 0x000BB9AA
		public bool IsControlledByTouch { get; set; } = true;

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x000BD7B3 File Offset: 0x000BB9B3
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x000BD7BB File Offset: 0x000BB9BB
		public bool IsControlledByVr { get; set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x000BD7C4 File Offset: 0x000BB9C4
		// (set) Token: 0x0600137A RID: 4986 RVA: 0x000BD7CC File Offset: 0x000BB9CC
		public bool AllowHandleInput { get; set; } = true;

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x000BD7D5 File Offset: 0x000BB9D5
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x000BD7DD File Offset: 0x000BB9DD
		public IInventory SplitSourceInventory { get; set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x000BD7E6 File Offset: 0x000BB9E6
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x000BD7EE File Offset: 0x000BB9EE
		public int SplitSourceSlotIndex { get; set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x000BD7F7 File Offset: 0x000BB9F7
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Input;
			}
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x000BD7FB File Offset: 0x000BB9FB
		public void SetSplitSourceInventoryAndSlot(IInventory inventory, int slotIndex)
		{
			this.SplitSourceInventory = inventory;
			this.SplitSourceSlotIndex = slotIndex;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000BD80C File Offset: 0x000BBA0C
		public Ray3? CalculateVrHandRay()
		{
			return null;
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x000BD824 File Offset: 0x000BBA24
		public void Update(float dt)
		{
			this.m_playerInput = default(PlayerInput);
			if (CommonLib.WorkType != WorkType.Local && !this.m_componentPlayer.PlayerData.IsMainPlayer)
			{
				return;
			}
			this.UpdateInputFromMouseAndKeyboard(this.m_componentPlayer.GameWidget.Input);
			this.UpdateInputFromGamepad(this.m_componentPlayer.GameWidget.Input);
			this.UpdateInputFromWidgets(this.m_componentPlayer.GameWidget.Input);
			if (this.m_playerInput.Jump)
			{
				if (Time.RealTime - this.m_lastJumpTime < 0.3)
				{
					this.m_playerInput.ToggleCreativeFly = true;
					this.m_lastJumpTime = 0.0;
				}
				else
				{
					this.m_lastJumpTime = Time.RealTime;
				}
			}
			this.m_playerInput.CameraMove = this.m_playerInput.Move;
			this.m_playerInput.CameraSneakMove = this.m_playerInput.SneakMove;
			this.m_playerInput.CameraLook = this.m_playerInput.Look;
			if (!Window.IsActive || !this.m_componentPlayer.PlayerData.IsReadyForPlaying)
			{
				this.m_playerInput = default(PlayerInput);
			}
			else if (this.m_componentPlayer.ComponentHealth.Health <= 0f || this.m_componentPlayer.ComponentSleep.SleepFactor > 0f || !this.m_componentPlayer.GameWidget.ActiveCamera.IsEntityControlEnabled)
			{
				this.m_playerInput = new PlayerInput
				{
					CameraMove = this.m_playerInput.CameraMove,
					CameraSneakMove = this.m_playerInput.CameraSneakMove,
					CameraLook = this.m_playerInput.CameraLook,
					TimeOfDay = this.m_playerInput.TimeOfDay,
					TakeScreenshot = this.m_playerInput.TakeScreenshot,
					KeyboardHelp = this.m_playerInput.KeyboardHelp
				};
			}
			else if (this.m_componentPlayer.GameWidget.ActiveCamera.UsesMovementControls)
			{
				this.m_playerInput.Move = Vector3.Zero;
				this.m_playerInput.SneakMove = Vector3.Zero;
				this.m_playerInput.Look = Vector2.Zero;
				this.m_playerInput.Jump = false;
				this.m_playerInput.ToggleSneak = false;
				this.m_playerInput.ToggleCreativeFly = false;
			}
			if (this.m_playerInput.Move.LengthSquared() > 1f)
			{
				this.m_playerInput.Move = Vector3.Normalize(this.m_playerInput.Move);
			}
			if (this.m_playerInput.SneakMove.LengthSquared() > 1f)
			{
				this.m_playerInput.SneakMove = Vector3.Normalize(this.m_playerInput.SneakMove);
			}
			if (this.SplitSourceInventory != null && this.SplitSourceInventory.GetSlotCount(this.SplitSourceSlotIndex) == 0)
			{
				this.SetSplitSourceInventoryAndSlot(null, -1);
			}
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000BDB05 File Offset: 0x000BBD05
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_componentGui = base.Entity.FindComponent<ComponentGui>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x000BDB40 File Offset: 0x000BBD40
		public void UpdateInputFromMouseAndKeyboard(WidgetInput input)
		{
			Vector3 viewPosition = this.m_componentPlayer.GameWidget.ActiveCamera.ViewPosition;
			Vector3 viewDirection = this.m_componentPlayer.GameWidget.ActiveCamera.ViewDirection;
			if (this.m_componentGui.ModalPanelWidget != null || DialogsManager.HasDialogs(this.m_componentPlayer.GuiWidget))
			{
				if (!input.IsMouseCursorVisible)
				{
					ViewWidget viewWidget = this.m_componentPlayer.ViewWidget;
					Vector2 value = viewWidget.WidgetToScreen(viewWidget.ActualSize / 2f);
					input.IsMouseCursorVisible = true;
					input.MousePosition = new Vector2?(value);
				}
			}
			else if (this.AllowHandleInput)
			{
				input.IsMouseCursorVisible = false;
				Vector2 zero = Vector2.Zero;
				int num = 0;
				if (Window.IsActive && Time.FrameDuration > 0f)
				{
					Point2 mouseMovement = input.MouseMovement;
					int mouseWheelMovement = input.MouseWheelMovement;
					zero.X = 0.02f * (float)mouseMovement.X / Time.FrameDuration / 60f;
					zero.Y = -0.02f * (float)mouseMovement.Y / Time.FrameDuration / 60f;
					num = mouseWheelMovement / 120;
					if (mouseMovement != Point2.Zero)
					{
						this.IsControlledByTouch = false;
					}
				}
				Vector3 vector = default(Vector3) + Vector3.UnitX * (input.IsKeyDown(Key.D) > false);
				vector += -Vector3.UnitZ * (input.IsKeyDown(Key.S) > false);
				vector += Vector3.UnitZ * (input.IsKeyDown(Key.W) > false);
				vector += -Vector3.UnitX * (input.IsKeyDown(Key.A) > false);
				vector += Vector3.UnitY * (input.IsKeyDown(Key.Space) > false);
				vector += -Vector3.UnitY * (input.IsKeyDown(Key.Shift) > false);
				this.m_playerInput.Look = this.m_playerInput.Look + new Vector2(MathUtils.Clamp(zero.X, -15f, 15f), MathUtils.Clamp(zero.Y, -15f, 15f));
				this.m_playerInput.Move = this.m_playerInput.Move + vector;
				this.m_playerInput.SneakMove = this.m_playerInput.SneakMove + vector;
				this.m_playerInput.Jump = (this.m_playerInput.Jump | input.IsKeyDownOnce(Key.Space));
				this.m_playerInput.ScrollInventory = this.m_playerInput.ScrollInventory - num;
				this.m_playerInput.Dig = (input.IsMouseButtonDown(MouseButton.Left) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Dig);
				this.m_playerInput.Hit = (input.IsMouseButtonDownOnce(MouseButton.Left) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Hit);
				this.m_playerInput.Aim = (input.IsMouseButtonDown(MouseButton.Right) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Aim);
				this.m_playerInput.Interact = (input.IsMouseButtonDownOnce(MouseButton.Right) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Interact);
				this.m_playerInput.ToggleSneak = (this.m_playerInput.ToggleSneak | input.IsKeyDownOnce(Key.Shift));
				this.m_playerInput.ToggleMount = (this.m_playerInput.ToggleMount | input.IsKeyDownOnce(Key.R));
				this.m_playerInput.ToggleCreativeFly = (this.m_playerInput.ToggleCreativeFly | input.IsKeyDownOnce(Key.F));
				this.m_playerInput.PickBlockType = (input.IsMouseButtonDownOnce(MouseButton.Middle) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.PickBlockType);
			}
			if (!DialogsManager.HasDialogs(this.m_componentPlayer.GuiWidget) && this.AllowHandleInput)
			{
				this.m_playerInput.ToggleInventory = (this.m_playerInput.ToggleInventory | input.IsKeyDownOnce(Key.E));
				this.m_playerInput.ToggleClothing = (this.m_playerInput.ToggleClothing | input.IsKeyDownOnce(Key.C));
				this.m_playerInput.TakeScreenshot = (this.m_playerInput.TakeScreenshot | input.IsKeyDownOnce(Key.P));
				this.m_playerInput.SwitchCameraMode = (this.m_playerInput.SwitchCameraMode | input.IsKeyDownOnce(Key.V));
				this.m_playerInput.TimeOfDay = (this.m_playerInput.TimeOfDay | input.IsKeyDownOnce(Key.T));
				this.m_playerInput.Lighting = (this.m_playerInput.Lighting | input.IsKeyDownOnce(Key.L));
				this.m_playerInput.Drop = (this.m_playerInput.Drop | input.IsKeyDownOnce(Key.Q));
				this.m_playerInput.EditItem = (this.m_playerInput.EditItem | input.IsKeyDownOnce(Key.G));
				this.m_playerInput.KeyboardHelp = (this.m_playerInput.KeyboardHelp | input.IsKeyDownOnce(Key.H));
				this.m_playerInput.CreateTeam = (this.m_playerInput.CreateTeam | input.IsKeyDownOnce(Key.N));
				this.m_playerInput.JoinTeam = (this.m_playerInput.JoinTeam | input.IsKeyDownOnce(Key.J));
				this.m_playerInput.LeaveTeam = (this.m_playerInput.LeaveTeam | input.IsKeyDownOnce(Key.B));
				this.m_playerInput.TogglePlayerShowType = (this.m_playerInput.TogglePlayerShowType | input.IsKeyDownOnce(Key.Z));
				this.m_playerInput.Precipitation = (this.m_playerInput.Precipitation | input.IsKeyDownOnce(Key.Y));
				this.m_playerInput.Fog = (this.m_playerInput.Fog | input.IsKeyDownOnce(Key.O));
				if (input.IsKeyDownOnce(Key.Number1))
				{
					this.m_playerInput.SelectInventorySlot = new int?(0);
				}
				if (input.IsKeyDownOnce(Key.Number2))
				{
					this.m_playerInput.SelectInventorySlot = new int?(1);
				}
				if (input.IsKeyDownOnce(Key.Number3))
				{
					this.m_playerInput.SelectInventorySlot = new int?(2);
				}
				if (input.IsKeyDownOnce(Key.Number4))
				{
					this.m_playerInput.SelectInventorySlot = new int?(3);
				}
				if (input.IsKeyDownOnce(Key.Number5))
				{
					this.m_playerInput.SelectInventorySlot = new int?(4);
				}
				if (input.IsKeyDownOnce(Key.Number6))
				{
					this.m_playerInput.SelectInventorySlot = new int?(5);
				}
				if (input.IsKeyDownOnce(Key.Number7))
				{
					this.m_playerInput.SelectInventorySlot = new int?(6);
				}
				if (input.IsKeyDownOnce(Key.Number8))
				{
					this.m_playerInput.SelectInventorySlot = new int?(7);
				}
				if (input.IsKeyDownOnce(Key.Number9))
				{
					this.m_playerInput.SelectInventorySlot = new int?(8);
				}
				if (input.IsKeyDownOnce(Key.Number0))
				{
					this.m_playerInput.SelectInventorySlot = new int?(9);
				}
			}
			ModsManager.HookAction("UpdateInput", delegate(ModLoader loader)
			{
				loader.UpdateInput(this, input);
				return false;
			});
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x000BE2BC File Offset: 0x000BC4BC
		public void UpdateInputFromGamepad(WidgetInput input)
		{
			Vector3 viewPosition = this.m_componentPlayer.GameWidget.ActiveCamera.ViewPosition;
			Vector3 viewDirection = this.m_componentPlayer.GameWidget.ActiveCamera.ViewDirection;
			if (this.m_componentGui.ModalPanelWidget != null || DialogsManager.HasDialogs(this.m_componentPlayer.GuiWidget))
			{
				if (!input.IsPadCursorVisible)
				{
					ViewWidget viewWidget = this.m_componentPlayer.ViewWidget;
					Vector2 padCursorPosition = viewWidget.WidgetToScreen(viewWidget.ActualSize / 2f);
					input.IsPadCursorVisible = true;
					input.PadCursorPosition = padCursorPosition;
				}
			}
			else
			{
				input.IsPadCursorVisible = false;
				Vector3 zero = Vector3.Zero;
				Vector2 padStickPosition = input.GetPadStickPosition(GamePadStick.Left, SettingsManager.GamepadDeadZone);
				Vector2 padStickPosition2 = input.GetPadStickPosition(GamePadStick.Right, SettingsManager.GamepadDeadZone);
				float padTriggerPosition = input.GetPadTriggerPosition(GamePadTrigger.Left, 0f);
				float padTriggerPosition2 = input.GetPadTriggerPosition(GamePadTrigger.Right, 0f);
				zero += new Vector3(2f * padStickPosition.X, 0f, 2f * padStickPosition.Y);
				zero += Vector3.UnitY * (input.IsPadButtonDown(GamePadButton.A) > false);
				zero += -Vector3.UnitY * (input.IsPadButtonDown(GamePadButton.RightShoulder) > false);
				this.m_playerInput.Move = this.m_playerInput.Move + zero;
				this.m_playerInput.SneakMove = this.m_playerInput.SneakMove + zero;
				this.m_playerInput.Look = this.m_playerInput.Look + 0.75f * padStickPosition2 * MathUtils.Pow(padStickPosition2.LengthSquared(), 0.25f);
				this.m_playerInput.Jump = (this.m_playerInput.Jump | input.IsPadButtonDownOnce(GamePadButton.A));
				this.m_playerInput.Dig = ((padTriggerPosition2 >= 0.5f) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Dig);
				this.m_playerInput.Hit = ((padTriggerPosition2 >= 0.5f && this.m_lastRightTrigger < 0.5f) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Hit);
				this.m_playerInput.Aim = ((padTriggerPosition >= 0.5f) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Aim);
				this.m_playerInput.Interact = ((padTriggerPosition >= 0.5f && this.m_lastLeftTrigger < 0.5f) ? new Ray3?(new Ray3(viewPosition, viewDirection)) : this.m_playerInput.Interact);
				this.m_playerInput.Drop = (this.m_playerInput.Drop | input.IsPadButtonDownOnce(GamePadButton.B));
				this.m_playerInput.ToggleMount = (this.m_playerInput.ToggleMount | (input.IsPadButtonDownOnce(GamePadButton.LeftThumb) || input.IsPadButtonDownOnce(GamePadButton.DPadUp)));
				this.m_playerInput.EditItem = (this.m_playerInput.EditItem | input.IsPadButtonDownOnce(GamePadButton.LeftShoulder));
				this.m_playerInput.ToggleSneak = (this.m_playerInput.ToggleSneak | input.IsPadButtonDownOnce(GamePadButton.RightShoulder));
				this.m_playerInput.SwitchCameraMode = (this.m_playerInput.SwitchCameraMode | (input.IsPadButtonDownOnce(GamePadButton.RightThumb) || input.IsPadButtonDownOnce(GamePadButton.DPadDown)));
				if (input.IsPadButtonDownRepeat(GamePadButton.DPadLeft))
				{
					this.m_playerInput.ScrollInventory = this.m_playerInput.ScrollInventory - 1;
				}
				if (input.IsPadButtonDownRepeat(GamePadButton.DPadRight))
				{
					this.m_playerInput.ScrollInventory = this.m_playerInput.ScrollInventory + 1;
				}
				if (padStickPosition != Vector2.Zero || padStickPosition2 != Vector2.Zero)
				{
					this.IsControlledByTouch = false;
				}
				this.m_lastLeftTrigger = padTriggerPosition;
				this.m_lastRightTrigger = padTriggerPosition2;
			}
			if (!DialogsManager.HasDialogs(this.m_componentPlayer.GuiWidget) && this.AllowHandleInput)
			{
				this.m_playerInput.ToggleInventory = (this.m_playerInput.ToggleInventory | input.IsPadButtonDownOnce(GamePadButton.X));
				this.m_playerInput.ToggleClothing = (this.m_playerInput.ToggleClothing | input.IsPadButtonDownOnce(GamePadButton.Y));
				this.m_playerInput.GamepadHelp = (this.m_playerInput.GamepadHelp | input.IsPadButtonDownOnce(GamePadButton.Start));
			}
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x000BE6B4 File Offset: 0x000BC8B4
		public void UpdateInputFromWidgets(WidgetInput input)
		{
			float num = MathUtils.Pow(1.25f, 10f * (SettingsManager.MoveSensitivity - 0.5f));
			float num2 = MathUtils.Pow(1.25f, 10f * (SettingsManager.LookSensitivity - 0.5f));
			float num3 = MathUtils.Clamp(this.m_subsystemTime.GameTimeDelta, 0f, 0.1f);
			ViewWidget viewWidget = this.m_componentPlayer.ViewWidget;
			this.m_componentGui.MoveWidget.Radius = 30f / num * this.m_componentGui.MoveWidget.GlobalScale;
			if (this.m_componentGui.ModalPanelWidget != null || this.m_subsystemTime.GameTimeFactor <= 0f || num3 <= 0f)
			{
				return;
			}
			Vector2 v = new Vector2((float)(SettingsManager.LeftHandedLayout ? 96 : -96), -96f);
			v = Vector2.TransformNormal(v, input.Widget.GlobalTransform);
			if (this.m_componentGui.ViewWidget != null && this.m_componentGui.ViewWidget.TouchInput != null)
			{
				this.IsControlledByTouch = true;
				TouchInput value = this.m_componentGui.ViewWidget.TouchInput.Value;
				Camera activeCamera = this.m_componentPlayer.GameWidget.ActiveCamera;
				Vector3 viewPosition = activeCamera.ViewPosition;
				Vector3 viewDirection = activeCamera.ViewDirection;
				Vector3 direction = Vector3.Normalize(activeCamera.ScreenToWorld(new Vector3(value.Position, 1f), Matrix.Identity) - viewPosition);
				Vector3 direction2 = Vector3.Normalize(activeCamera.ScreenToWorld(new Vector3(value.Position + v, 1f), Matrix.Identity) - viewPosition);
				if (value.InputType == TouchInputType.Tap)
				{
					if (SettingsManager.LookControlMode == LookControlMode.SplitTouch)
					{
						this.m_playerInput.Interact = new Ray3?(new Ray3(viewPosition, viewDirection));
						this.m_playerInput.Hit = new Ray3?(new Ray3(viewPosition, viewDirection));
					}
					else
					{
						this.m_playerInput.Interact = new Ray3?(new Ray3(viewPosition, direction));
						this.m_playerInput.Hit = new Ray3?(new Ray3(viewPosition, direction));
					}
				}
				else if (value.InputType == TouchInputType.Hold && value.DurationFrames > 1 && value.Duration > 0.2f)
				{
					if (SettingsManager.LookControlMode == LookControlMode.SplitTouch)
					{
						this.m_playerInput.Dig = new Ray3?(new Ray3(viewPosition, viewDirection));
						this.m_playerInput.Aim = new Ray3?(new Ray3(viewPosition, direction2));
					}
					else
					{
						this.m_playerInput.Dig = new Ray3?(new Ray3(viewPosition, direction));
						this.m_playerInput.Aim = new Ray3?(new Ray3(viewPosition, direction2));
					}
					this.m_isViewHoldStarted = true;
				}
				else if (value.InputType == TouchInputType.Move)
				{
					if (SettingsManager.LookControlMode == LookControlMode.EntireScreen || SettingsManager.LookControlMode == LookControlMode.SplitTouch)
					{
						Vector2 v2 = Vector2.TransformNormal(value.Move, this.m_componentGui.ViewWidget.InvertedGlobalTransform);
						Vector2 vector = num2 / num3 * new Vector2(0.0006f, -0.0006f) * v2 * MathUtils.Pow(v2.LengthSquared(), 0.125f);
						this.m_playerInput.Look = this.m_playerInput.Look + vector;
					}
					if (this.m_isViewHoldStarted)
					{
						if (SettingsManager.LookControlMode == LookControlMode.SplitTouch)
						{
							this.m_playerInput.Dig = new Ray3?(new Ray3(viewPosition, viewDirection));
							this.m_playerInput.Aim = new Ray3?(new Ray3(viewPosition, direction2));
						}
						else
						{
							this.m_playerInput.Dig = new Ray3?(new Ray3(viewPosition, direction));
							this.m_playerInput.Aim = new Ray3?(new Ray3(viewPosition, direction2));
						}
					}
				}
			}
			else
			{
				this.m_isViewHoldStarted = false;
			}
			if (this.m_componentGui.MoveWidget != null && this.m_componentGui.MoveWidget.TouchInput != null)
			{
				this.IsControlledByTouch = true;
				float radius = this.m_componentGui.MoveWidget.Radius;
				TouchInput value2 = this.m_componentGui.MoveWidget.TouchInput.Value;
				if (value2.InputType == TouchInputType.Tap)
				{
					this.m_playerInput.Jump = true;
				}
				else if (value2.InputType == TouchInputType.Move || value2.InputType == TouchInputType.Hold)
				{
					Vector2 v3 = Vector2.TransformNormal(value2.Move, this.m_componentGui.ViewWidget.InvertedGlobalTransform);
					Vector2 vector2 = num / num3 * new Vector2(0.003f, -0.003f) * v3 * MathUtils.Pow(v3.LengthSquared(), 0.175f);
					this.m_playerInput.SneakMove.X = this.m_playerInput.SneakMove.X + vector2.X;
					this.m_playerInput.SneakMove.Z = this.m_playerInput.SneakMove.Z + vector2.Y;
					Vector2 vector3 = Vector2.TransformNormal(value2.TotalMoveLimited, this.m_componentGui.ViewWidget.InvertedGlobalTransform);
					this.m_playerInput.Move.X = this.m_playerInput.Move.X + ComponentInput.ProcessInputValue(vector3.X * viewWidget.GlobalScale, 0.2f * radius, radius);
					this.m_playerInput.Move.Z = this.m_playerInput.Move.Z + ComponentInput.ProcessInputValue((0f - vector3.Y) * viewWidget.GlobalScale, 0.2f * radius, radius);
				}
			}
			if (this.m_componentGui.MoveRoseWidget != null)
			{
				if (this.m_componentGui.MoveRoseWidget.Direction != Vector3.Zero || this.m_componentGui.MoveRoseWidget.Jump)
				{
					this.IsControlledByTouch = true;
				}
				this.m_playerInput.Move = this.m_playerInput.Move + this.m_componentGui.MoveRoseWidget.Direction;
				this.m_playerInput.SneakMove = this.m_playerInput.SneakMove + this.m_componentGui.MoveRoseWidget.Direction;
				this.m_playerInput.Jump = (this.m_playerInput.Jump | this.m_componentGui.MoveRoseWidget.Jump);
			}
			if (this.m_componentGui.LookWidget != null && this.m_componentGui.LookWidget.TouchInput != null)
			{
				this.IsControlledByTouch = true;
				TouchInput value3 = this.m_componentGui.LookWidget.TouchInput.Value;
				if (value3.InputType == TouchInputType.Tap)
				{
					this.m_playerInput.Jump = true;
					return;
				}
				if (value3.InputType == TouchInputType.Move)
				{
					Vector2 v4 = Vector2.TransformNormal(value3.Move, this.m_componentGui.ViewWidget.InvertedGlobalTransform);
					Vector2 vector4 = num2 / num3 * new Vector2(0.0006f, -0.0006f) * v4 * MathUtils.Pow(v4.LengthSquared(), 0.125f);
					this.m_playerInput.Look = this.m_playerInput.Look + vector4;
				}
			}
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x000BEDDB File Offset: 0x000BCFDB
		public static float ProcessInputValue(float value, float deadZone, float saturationZone)
		{
			return MathUtils.Sign(value) * MathUtils.Clamp((MathUtils.Abs(value) - deadZone) / (saturationZone - deadZone), 0f, 1f);
		}

		// Token: 0x04000C98 RID: 3224
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000C99 RID: 3225
		public ComponentGui m_componentGui;

		// Token: 0x04000C9A RID: 3226
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000C9B RID: 3227
		public PlayerInput m_playerInput;

		// Token: 0x04000C9C RID: 3228
		public bool m_isViewHoldStarted;

		// Token: 0x04000C9D RID: 3229
		public double m_lastJumpTime;

		// Token: 0x04000C9E RID: 3230
		public float m_lastLeftTrigger;

		// Token: 0x04000C9F RID: 3231
		public float m_lastRightTrigger;

		// Token: 0x04000CA0 RID: 3232
		public Vector2 m_vrSmoothLook;
	}
}
