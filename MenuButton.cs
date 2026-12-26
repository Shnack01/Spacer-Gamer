using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpacerGamer
{
    public class MenuButton
    {
        public Rectangle Bounds { get; private set; }
        public string Label { get; set; }
        public static bool ShowBounds = true; 
        private static Texture2D _pixel;
        public SpriteEffects Effects { get; set; } = SpriteEffects.None;
        private static void DrawOutline(SpriteBatch spriteBatch, Rectangle r, Color color, int thickness = 2)
        {
            if (_pixel == null)
            {
                _pixel = new Texture2D(spriteBatch.GraphicsDevice, 1, 1);
                _pixel.SetData(new[] { Color.White });
            }

            spriteBatch.Draw(_pixel, new Rectangle(r.Left, r.Top, r.Width, thickness), color);                  // top
            spriteBatch.Draw(_pixel, new Rectangle(r.Left, r.Bottom - thickness, r.Width, thickness), color);   // bottom
            spriteBatch.Draw(_pixel, new Rectangle(r.Left, r.Top, thickness, r.Height), color);                 // left
            spriteBatch.Draw(_pixel, new Rectangle(r.Right - thickness, r.Top, thickness, r.Height), color);    // right
        }
        public MenuButton(string label, Vector2 center, Texture2D texture, float scale)
        {
            Label = label;
            SetPosition(center, texture, scale);
        }

        public void SetPosition(Vector2 center, Texture2D texture, float scale)
        {
            int w = (int)(texture.Width * scale);
            int h = (int)(texture.Height * scale);
            Bounds = new Rectangle((int)(center.X - w / 2f), (int)(center.Y - h / 2f), w, h);
        }

        public bool IsClicked(Point virtualMousePos, MouseState mouseState, MouseState prevMouseState)
        {
            return Bounds.Contains(virtualMousePos) &&
                   mouseState.LeftButton == ButtonState.Pressed &&
                   prevMouseState.LeftButton == ButtonState.Released;
        }

        
        public bool IsDown(Point virtualMousePos, MouseState mouseState)
        {
            return Bounds.Contains(virtualMousePos) &&
                   mouseState.LeftButton == ButtonState.Pressed;
        }

        public bool Selected { get; set; }

        public void UpdateHover(Point virtualMousePos)
        {
            Selected = Bounds.Contains(virtualMousePos);
        }

        public void Draw(SpriteBatch spriteBatch, SpriteFont font, Texture2D buttonTexture, Color? tint = null)
        {
            if (Selected)
            {
                Rectangle glow = Bounds;
                glow.Inflate(8, 8);                                       // 8 px bigger on each side
                spriteBatch.Draw(buttonTexture, glow, null, Color.Cyan * 0.35f, 0f, Vector2.Zero, Effects, 0f);
            }

            Color color = tint ?? (Selected ? Color.White : new Color(200, 200, 200));
            spriteBatch.Draw(buttonTexture, Bounds, null, color, 0f, Vector2.Zero, Effects, 0f);

            Vector2 size = font.MeasureString(Label);
            Vector2 pos = Bounds.Center.ToVector2() - size / 2f;
            spriteBatch.DrawString(font, Label, new Vector2((int)pos.X, (int)pos.Y), Color.White);
           
            if (ShowBounds) DrawOutline(spriteBatch, Bounds, Color.Red);
        }
    }
}