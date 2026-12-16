namespace TyrAds.Internal.UI.InitializationWizard.Components
{
    internal readonly struct TextLinkRange
    {
        public readonly string LinkText;
        public readonly string LinkRenderableText;
        public readonly int RenderableStart;
        public readonly int Length;

        public TextLinkRange(
            string linkText,
            string linkRenderableText,
            int renderableStart,
            int length)
        {
            LinkText = linkText;
            LinkRenderableText = linkRenderableText;
            RenderableStart = renderableStart;
            Length = length;
        }
    }
}
