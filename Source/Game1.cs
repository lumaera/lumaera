using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Lumaera.Audio;

namespace Lumaera;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;

    private SpriteBatch _spriteBatch;
    private SpriteFont _font;

    private AudioEngine _audio;

    private BasicEffect _effect;
    private VertexPositionColor[] _vertices;
    private short[] _indices;
    private float _rotation;

    private double _maxTimeDiff = double.MinValue;
    private double _minTimeDiff = double.MaxValue;
    private double _lastTimeDiff = 0;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _audio = new AudioEngine();
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        IsFixedTimeStep = false;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _font = Content.Load<SpriteFont>("Fonts/DefaultFont");

        _effect = new BasicEffect(GraphicsDevice)
        {

            VertexColorEnabled = true,
            LightingEnabled = false,
            View = Matrix.CreateLookAt(
                new Vector3(3, 3, 5),
                Vector3.Zero,
                Vector3.Up
            ),
            Projection = Matrix.CreatePerspectiveFieldOfView(
                MathHelper.ToRadians(45),
                GraphicsDevice.Viewport.AspectRatio,
                0.1f,
                100f
            )
        };
        _vertices =
        [
            new VertexPositionColor(new(-1, -1, -1), Color.Red),
            new VertexPositionColor(new( 1, -1, -1), Color.Red),
            new VertexPositionColor(new( 1,  1, -1), Color.Red),
            new VertexPositionColor(new(-1,  1, -1), Color.Red),

            new VertexPositionColor(new(-1, -1,  1), Color.Blue),
            new VertexPositionColor(new( 1, -1,  1), Color.Blue),
            new VertexPositionColor(new( 1,  1,  1), Color.Blue),
            new VertexPositionColor(new(-1,  1,  1), Color.Blue)
        ];
        _indices =
        [
            0, 2, 1, 0, 3, 2,
            4, 5, 6, 4, 6, 7,
            0, 1, 5, 0, 5, 4,
            2, 3, 7, 2, 7, 6,
            0, 4, 7, 0, 7, 3,
            1, 2, 6, 1, 6, 5
        ];

        _audio.PlayMusic("C:\\Users\\Chris\\Desktop\\song.egg");
    }

    protected override void Update(GameTime gameTime)
    {
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _rotation += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _effect.World = Matrix.CreateRotationY(_rotation) * Matrix.CreateRotationX(_rotation * 0.5f);

        _lastTimeDiff = gameTime.TotalGameTime.TotalSeconds - _audio.Time.TotalSeconds;
        if (_lastTimeDiff > _maxTimeDiff)
        {
            _maxTimeDiff = _lastTimeDiff;
        }
        if (_lastTimeDiff < _minTimeDiff)
        {
            _minTimeDiff = _lastTimeDiff;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // Render 3D Scene.
        GraphicsDevice.DepthStencilState = DepthStencilState.Default;
        GraphicsDevice.RasterizerState = RasterizerState.CullClockwise;
        foreach (var pass in _effect.CurrentTechnique.Passes)
        {
            pass.Apply();
            GraphicsDevice.DrawUserIndexedPrimitives(
                PrimitiveType.TriangleList,
                _vertices,
                0,
                _vertices.Length,
                _indices,
                0,
                _indices.Length / 3
            );
        }

        // Render overlay.
        _spriteBatch.Begin();
        _spriteBatch.DrawString(
            _font, 
            $"FPS: {1 / gameTime.ElapsedGameTime.TotalSeconds:N2}\nAudio Time: {_audio.Time.TotalSeconds:N3}s\nTime Diff: {_lastTimeDiff * 1000:N0}ms (Min: {_minTimeDiff * 1000:N0}, Max: {_maxTimeDiff * 1000:N0})",
            new Vector2(16, 16), 
            Color.White
        );
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _audio.Dispose();
        }
        base.Dispose(disposing);
    }

}
