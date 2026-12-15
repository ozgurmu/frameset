namespace FrameSet
{
    internal static class FrameSetPresets
    {
        public static readonly (string label, int width, int height)[] Sizes =
        {
            ("Full HD",1920,1080), ("QHD",2560,1440), ("2K",2048,1080),
            ("4K",3840,2160), ("Mobile",1080,1920), ("Square",1080,1080)
        };

        public static readonly string[] Keys = "A B C D E F G H I J K L M N O P Q R S T U V W X Y Z F1 F2 F3 F4 F5 F6 F7 F8 F9 F10 F11 F12".Split(' ');
    }
}
