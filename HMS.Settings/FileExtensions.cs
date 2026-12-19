using System;
using System.Collections.Generic;
using System.Text;

namespace HMS.Settings
{
    public static class FileExtensions
    {
        public static readonly string[] ImageAllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };
        public static readonly string[] Image3DAllowedExtensions =
{
            ".glb"
        };
        public static readonly string[] VoiceOverAllowedExtensions =
        {
            ".opus"
        };
    }
}
