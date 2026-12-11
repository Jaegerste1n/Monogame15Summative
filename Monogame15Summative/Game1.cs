using System;
using System.Reflection.Emit;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame15Summative
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D houseTexture, boomTexture, dinoTexture, rectangleTexture, circleTexture, marioSleepTexture, marioAngryTexture, quitTexture;
        Vector2 houseSpeed;
        Rectangle quitRect, houseRect, window, plumberRect;
        MouseState mouseState;
        MouseState prevMouseState;
        SpriteFont text;
        SoundEffect explosion;
        Random generator = new Random();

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
            Window.Title = "Horse";
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            screen = Screen.Intro;
            quitRect = new Rectangle(700, 550, 100, 50);
            houseRect = new Rectangle(25, 25, 100, 100);
            houseSpeed = new Vector2(10, 10);
            plumberRect = new Rectangle(400, 300, 80, 80);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            houseTexture = Content.Load<Texture2D>("house");
            boomTexture = Content.Load<Texture2D>("boom");
            dinoTexture = Content.Load<Texture2D>("dino");
            rectangleTexture = Content.Load<Texture2D>("rectangle");
            circleTexture = Content.Load<Texture2D>("circle");
            marioSleepTexture = Content.Load<Texture2D>("marioSleep");
            marioAngryTexture = Content.Load<Texture2D>("marioAngry");
            quitTexture = Content.Load<Texture2D>("quit");

            text = Content.Load<SpriteFont>("File");
            explosion = Content.Load<SoundEffect>("explosion");


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            prevMouseState = mouseState;
            _spriteBatch.Begin();
            mouseState = Mouse.GetState();
            houseRect.X += (int)houseSpeed.X;
            houseRect.Y += (int)houseSpeed.Y;
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                if (screen == Screen.Intro)
                {
                    screen = Screen.Anim;
                }

            }
            int rng = generator.Next(0, 700);
            int rng2 = generator.Next(0, 500);
            if (quitRect.Contains(mouseState.Position))
            {
                quitRect.X = rng;
                quitRect.Y = rng2;
                
            }

            if (mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released)
            {
                if (quitRect.Contains(mouseState.Position))
                {
                    screen = Screen.End;
                }
            }
            if (houseRect.Right > window.Width || houseRect.Left < 0)
            {
                houseSpeed.X *= -1;

            }
            if (houseRect.Bottom > window.Height || houseRect.Top < 0)
            {
                houseSpeed.Y *= -1;

            }
            if (houseRect.Contains (plumberRect))
            {
                houseSpeed.X *= -1;
                houseSpeed.Y *= -1;
                plumberRect.X = rng;
                plumberRect.Y = rng2;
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
                _spriteBatch.DrawString(text, "Left Click to release Horace", new Vector2(100, 50), Color.White);
            }
            else if (screen == Screen.Anim)
            {
                _spriteBatch.Draw(houseTexture, houseRect, Color.White);
                _spriteBatch.DrawString(text, "The Quick Brown Fox Kickflips The Lazy Dog", new Vector2(100, 50), Color.White);
                _spriteBatch.Draw(marioSleepTexture, plumberRect, Color.White);
                _spriteBatch.Draw(quitTexture, quitRect, Color.White);
            }
            else if (screen == Screen.End)
            {
                _spriteBatch.Draw(houseTexture, new Vector2(100, 100), Color.Red);
                _spriteBatch.DrawString(text, "Horace is dead and it's all your fault.", new Vector2(100, 50), Color.White);
            }
            _spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
