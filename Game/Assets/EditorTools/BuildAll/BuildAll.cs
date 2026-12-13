using UnityEngine;

namespace Stringer.EditorTools
{
    /// <summary>
    /// Regenerates everything Prototype 1 builds from code, in order, in one headless run:
    ///   Unity -batchmode -projectPath Game -executeMethod Stringer.EditorTools.BuildAll.P1 -quit
    /// Later builders append their step here.
    /// </summary>
    public static class BuildAll
    {
        public static void P1()
        {
            PixelRenderBuilder.Build();
            P1SceneBuilder.Build();
            P1PlayerBuilder.Build();
            P1StagingBuilder.Build();
            P1PropsBuilder.Build();
            P1ViewfinderBuilder.Build();
            P1CopBuilder.Build();
            P1TakeBuilder.Build();
            P1DebugBuilder.Build();
            Debug.Log("BuildAll.P1: done.");
        }
    }
}
