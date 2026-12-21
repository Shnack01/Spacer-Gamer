using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace SpacerGamer
{
    public class MenuButton
    {
        public Rectangle Bounds { get; private set; }
        public string Label { get; set; }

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
                spriteBatch.Draw(buttonTexture, glow, Color.Cyan * 0.35f);
            }

            Color color = tint ?? (Selected ? Color.White : new Color(200, 200, 200));
            spriteBatch.Draw(buttonTexture, Bounds, color);

            Vector2 size = font.MeasureString(Label);
            Vector2 pos = Bounds.Center.ToVector2() - size / 2f;
            spriteBatch.DrawString(font, Label, new Vector2((int)pos.X, (int)pos.Y), Color.White);
        }
    }
}