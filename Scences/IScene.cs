namespace SilkNet2DEngine.Scences;

/// <summary>
/// Interface for renderable scenes
/// </summary>
public interface IScene
{
    /// <summary>
    /// Called when the scene is first loaded
    /// </summary>
    void Initialize();

    /// <summary>
    /// Called every frame to update scene state
    /// </summary>
    /// <param name="deltaTime">Time elapsed since last frame in seconds</param>
    void Update(double deltaTime);

    /// <summary>
    /// Called every frame to render the scene
    /// </summary>
    /// <param name="renderer2D">2D rendering interface</param>
    /// <param name="renderer3D">3D rendering interface</param>
    void Render(Renderer2D renderer2D, Renderer3D renderer3D);

    /// <summary>
    /// Called when the window is resized
    /// </summary>
    void OnResize(int width, int height);
}
