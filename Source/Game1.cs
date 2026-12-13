using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Lumaera.Audio;

namespace Lumaera;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private AudioEngine _audio;

    private BasicEffect _effect;
    private VertexPositionColor[] _vertices;
    private short[] _indices;

    private float _rotation;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _audio = new AudioEngine();
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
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

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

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
