using System.Windows.Media;

namespace BSU.UI.Base.Shaders
{
    public static class DefaultShaderEffect
    {
        private static readonly TintShaderEffect _disableEffectObject;

        static DefaultShaderEffect()
        {
            _disableEffectObject = new TintShaderEffect() { TintColor = Colors.WhiteSmoke };
        }

        public static TintShaderEffect DisableEffectObject
        {
            get { return _disableEffectObject; }
        }
    }
}