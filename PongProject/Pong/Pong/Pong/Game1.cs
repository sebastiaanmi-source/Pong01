using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

class Pong : Game
{
    GraphicsDeviceManager graphics;
    SpriteBatch spriteBatch;
    Texture2D blauweSpeler;
    Vector2 balloonPosition;
    [STAThread]
    static void Main()
    {
        Pong game = new Pong();
        game.Run();
    }

    public Pong()
    {
        Content.RootDirectory = "Content";
        graphics = new GraphicsDeviceManager(this);
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        blauweSpeler = Content.Load<Texture2D>("blauweSpeler");
    }

    protected override void Update(GameTime gameTime)
    {

        MouseState currentMouseState = Mouse.GetState();
        balloonPosition = new Vector2(currentMouseState.X, currentMouseState.Y);
    }

    protected override void Draw(GameTime gameTime)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(blauweSpeler, balloonPosition, Color.White);
        spriteBatch.End();
    }
}
