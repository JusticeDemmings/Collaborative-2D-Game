using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public class themenu
    {
        string title;
        static Texture2D Logo;
        public bool starting = false;
        float outlinesize = 5f;
        public void Setup()
        {
            Graphics.Scale = 3f;
            Logo = Graphics.LoadTexture("../../../MohawkGame2D/Assets/graphics/Title.png"); // A placeholder is currently being used
        }

        public void Update()
        {
            Window.ClearBackground(Color.Black); //

            Vector2 buttonSize = Logo.Size * 3;
            Vector2 buttonPosition = new Vector2(Window.Width / 2 - buttonSize.X * 0.5f, 100);
            

            Vector2 mousePosition = Input.GetMousePosition(); // this makes sure the mouse position is being tracked and checks if it's on the button
            if (mousePosition.X >= buttonPosition.X && mousePosition.X <= buttonPosition.X + buttonSize.X &&
                mousePosition.Y >= buttonPosition.Y && mousePosition.Y <= buttonPosition.Y + buttonSize.Y)
            {
                Draw.FillColor = new Color(105, 27, 194); //outline color

                Draw.Rectangle(buttonPosition.X - outlinesize, buttonPosition.Y - outlinesize, buttonSize.X + 2 * outlinesize, buttonSize.Y + 2 * outlinesize); //the outline 

                if (Input.IsMouseButtonDown(MouseButton.Left)) // CLICK THE BUTTON
                {
                    starting = true;
                }
            }
            Graphics.Draw(Logo, buttonPosition.X, buttonPosition.Y);
            Text.Color = Color.White;
            Text.Draw("Click the logo to START", 775, 900); // press start

        }
    }
}
