using UnityEngine;
using Screen = UnityEngine.Device.Screen;

namespace AspectRatio
{
    public class ChangingAspectRatioState : IState
    {
        private int lastStableHeight;
        private int lastStableWidth;
        
        public void Tick(){}

        public void OnEnter(object data)
        {
            (lastStableHeight, lastStableWidth) = ((int, int)) data;
        }

        public void OnExit()
        {
            if (lastStableWidth != Screen.width)
                Screen.SetResolution(Screen.width, Mathf.FloorToInt(Screen.width * (9f / 16f)),
                    FullScreenMode.Windowed);
            else if (lastStableHeight != Screen.height)
                Screen.SetResolution(Mathf.FloorToInt(Screen.height * (16f / 9f)), Screen.height,
                    FullScreenMode.Windowed);
        }
    }
}