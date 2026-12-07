using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame15Summative
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D houseTexture;
        MouseState mouseState;
        SpriteFont text;

        enum Screen
        {
            Intro, Anim, End
        }
        Screen screen;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            screen = Screen.Intro;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            houseTexture = Content.Load<Texture2D>("house");
            text = Content.Load<SpriteFont>("File");


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _spriteBatch.Begin();
            mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                if (screen == Screen.Intro)
                {
                    screen = Screen.Anim;
                }
                
            }
            if (mouseState.RightButton == ButtonState.Pressed)
            {
                if (screen == Screen.Anim)
                {
                    screen = Screen.End;
                }
            }
            
            _spriteBatch.End();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            if (screen == Screen.Intro)
            {
                _spriteBatch.Draw(houseTexture, new Vector2(100, 100), Color.White);
                _spriteBatch.DrawString(text, "Placeholder Horse Something Something LMB", new Vector2(100, 50), Color.White);
            }
            if (screen == Screen.Anim)
            {
                _spriteBatch.Draw(houseTexture, new Vector2(100, 100), Color.White);
                _spriteBatch.DrawString(text, "Placeholder Horse Something Something RMB", new Vector2(100, 50), Color.White);
            }
            if (screen == Screen.End)
            {
                _spriteBatch.Draw(houseTexture, new Vector2(100, 100), Color.White);
                _spriteBatch.DrawString(text, "Placeholder Horse Something Something The End", new Vector2(100, 50), Color.White);
            }
            _spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
