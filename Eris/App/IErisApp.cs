using Eris.Data;
using Eris.Input;
using Eris.Renderer;

namespace Eris.App;

public interface IErisApp
{
    public void Init();
    public void Update();
    public void Draw();
    public void Cleanup();
}