using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpacerGamer.Collisions;

namespace SpacerGamer
{
    public class ShipUpgrade : GameScreen
    {
        private const int VirtualWidth = 800;
        private const int VirtualHeight = 480;
        private SpaceGame _spaceGame;
        private MenuButton splitButton;
        private MenuButton deathButton;
        private PlayerData playerData;
        private GamePadState priorGamePadState;
        private Texture2D buttonTexture;
        private Rectangle splitButtonBounds = new Rectangle(300, 150, 200, 75);
        private Rectangle rayButtonBounds = new Rectangle(300, 250, 200, 75);
        private Rectangle singleButtonBounds = new Rectangle(300, 350, 200, 75);
        private Rectangle backgroundBounds = new Rectangle(180, 50, 460, 75);
        private MouseState mouseState = new MouseState();
        private GamePadState gamePadState = new GamePadState();
        private KeyboardState keyboardState = new KeyboardState();
        private KeyboardState priorKeyboardState;
        private ShipBase _ship;
        private SingleShot singleShot;
        private SplitShot splitShot;
        private DeathRay deathRay;
        private Texture2D newButtonTexture;
        private Texture2D badButtonTexture;
        private Texture2D goodButtonTexture;
        public ShipUpgrade(Game game, ShipBase ship, PlayerData p, HashSet<WeaponBase> w)
        {
            _spaceGame = game as SpaceGame;
            _ship = ship;
            playerData = p;
            foreach(WeaponBase b in w) 
            {
                if(b is SingleShot) singleShot = (SingleShot)b;
                else if(b is SplitShot) splitShot = (SplitShot)b;
                else if(b is DeathRay) deathRay = (DeathRay)b;
            }
            Vector2 splitCenter = new Vector2(splitButtonBounds.Center.X, splitButtonBounds.Center.Y);
        }
        private void GetViewportScale(out float scale, out Vector2 offset)
        {
            var vp = ScreenManager.GraphicsDevice.Viewport;
            float scaleX = (float)vp.Width / VirtualWidth;
            float scaleY = (float)vp.Height / VirtualHeight;
            scale = Math.Min(scaleX, scaleY);

            float offsetX = (vp.Width - VirtualWidth * scale) * 0.5f;
            float offsetY = (vp.Height - VirtualHeight * scale) * 0.5f;
            offset = new Vector2(offsetX, offsetY);
        }
        private Point ScreenToVirtual(Point screenPos)
        {
            GetViewportScale(out float scale, out Vector2 offset);
            int vx = (int)((screenPos.X - offset.X) / scale);
            int vy = (int)((screenPos.Y - offset.Y) / scale);
            return new Point(vx, vy);
        }
        public override void Update(GameTime gameTime, bool otherScreenHasFocus, bool coveredByOtherScreen)
        {
            EnsureAssetsLoaded();
            priorKeyboardState = keyboardState;
            priorGamePadState = gamePadState;
            keyboardState = Keyboard.GetState();
            gamePadState = GamePad.GetState(0);
            mouseState = Mouse.GetState();
            Point virtualMouse = ScreenToVirtual(mouseState.Position);
            if((splitButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                if(splitShot.unlocked) _ship.weapon = splitShot;
                else if(playerData.Money >= splitShot.cost)
                {
                    splitShot.unlocked = true;
                    playerData.Money -= splitShot.cost;
                }
                
                
            }
            if(((singleButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start))) && singleShot.unlocked)
            {
                _ship.weapon = singleShot;
                
            }
            if((rayButtonBounds.Contains(virtualMouse) && mouseState.LeftButton == ButtonState.Pressed) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                if(deathRay.unlocked) _ship.weapon = deathRay;
                else if(playerData.Money >= deathRay.cost)
                {
                    deathRay.unlocked = true;
                    playerData.Money -= deathRay.cost;
                }
                
            }
            if((keyboardState.IsKeyUp(Keys.Escape) && priorKeyboardState.IsKeyDown(Keys.Escape)) || (gamePadState.IsButtonDown(Buttons.Start) && priorGamePadState.IsButtonUp(Buttons.Start)))
            {
                ExitScreen();
            }
            if (mouseState.LeftButton == ButtonState.Pressed) SyncSave();
            base.Update(gameTime, otherScreenHasFocus, coveredByOtherScreen);
            
        }
        private void SyncSave()
        {
            playerData.UnlockedWeapons.Clear();
            playerData.UnlockedWeapons.Add("SingleShot");
            if (splitShot.unlocked) playerData.UnlockedWeapons.Add("SplitShot");
            if (deathRay.unlocked) playerData.UnlockedWeapons.Add("DeathRay");
            playerData.EquippedWeapon = _ship.weapon.GetType().Name;
            SaveManager.Save(playerData);
        }
        private void EnsureAssetsLoaded()
        {
            if (newButtonTexture != null || ScreenManager == null)
                return;

            var device = ScreenManager.GraphicsDevice;
            var content = ScreenManager.Game.Content;

            buttonTexture = new Texture2D(device, 1, 1);
            buttonTexture.SetData(new[] { Color.White });

            newButtonTexture = content.Load<Texture2D>("Button");
            badButtonTexture = content.Load<Texture2D>("EvilButton");
            goodButtonTexture = content.Load<Texture2D>("GoodButton");

            Vector2 splitCenter = new Vector2(splitButtonBounds.Center.X, splitButtonBounds.Center.Y);
            splitButton = new MenuButton("Split Shot", splitCenter, newButtonTexture, 3f);
            Vector2 deathCenter = new Vector2(rayButtonBounds.Center.X, rayButtonBounds.Center.Y);
            deathButton = new MenuButton("Death Ray", deathCenter, newButtonTexture, 3f);
        }
        public override void Draw(GameTime gameTime)
        {
            EnsureAssetsLoaded();
            if (buttonTexture == null)
            {
                buttonTexture = new Texture2D(ScreenManager.GraphicsDevice, 1, 1);
                buttonTexture.SetData(new[] { Color.White });
                newButtonTexture = ScreenManager.Game.Content.Load<Texture2D>("Button");
                badButtonTexture = ScreenManager.Game.Content.Load<Texture2D>("EvilButton");
                goodButtonTexture = ScreenManager.Game.Content.Load<Texture2D>("GoodButton");
            }

            GetViewportScale(out float scale, out Vector2 offset);
            Matrix transform =
                Matrix.CreateScale(scale, scale, 1f) *
                Matrix.CreateTranslation(offset.X, offset.Y, 0f);

            var sb = ScreenManager.SpriteBatch;

            sb.Begin(
            sortMode: SpriteSortMode.Deferred,
            blendState: BlendState.AlphaBlend,
            samplerState: SamplerState.PointClamp);
            string m = $"${playerData.Money}";

            sb.DrawString(ScreenManager.MenuFont, m, new Vector2(ScreenManager.GraphicsDevice.Viewport.Width - ScreenManager.MenuFont.MeasureString(m).X - 20, 20), Color.White);
            sb.Draw(buttonTexture, backgroundBounds, Color.DarkCyan);
            
            
            sb.Draw(buttonTexture, singleButtonBounds, Color.BlueViolet);
            sb.DrawString(ScreenManager.MenuFont, $"Current Weapon: {_ship.weapon.name}", new Vector2(200, 70), Color.White);
            if (splitButton != null)
            {
                if (splitShot.unlocked)
                {
                    splitButton.Label = "Split Shot";
                    splitButton.Draw(sb, ScreenManager.MenuFont, newButtonTexture, Color.BlueViolet);
                }
                else
                {
                    splitButton.Label = $"Split Shot - ${splitShot.cost}";
                    splitButton.Draw(sb, ScreenManager.MenuFont, badButtonTexture, Color.DarkGray);
                }
            }
            if (deathButton != null)
            {
                if(deathRay.unlocked)
                {
                    deathButton.Label = "Death Ray";
                    deathButton.Draw(sb, ScreenManager.MenuFont, newButtonTexture, Color.BlueViolet);
                }
                else
                {
                    sb.Draw(buttonTexture, rayButtonBounds, Color.DarkGray);
                    sb.DrawString(ScreenManager.MenuFont, $"Death Ray    - ${deathRay.cost}", new Vector2(320, 270), Color.White);
                }
            }
            sb.DrawString(ScreenManager.MenuFont, $"Single Shot", new Vector2(320, 370), Color.White);

            sb.End();
            base.Draw(gameTime);
        }

        

    }
}