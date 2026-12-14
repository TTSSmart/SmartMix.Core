using System.Drawing;

namespace BSU.Utils.Extentions
{
    public static class ImageExtention
    {
        public static byte[] ConvertToImageByByte(this Image image)
        {
            var imageConverter = new ImageConverter();
            byte[] xByte = (byte[])imageConverter.ConvertTo(image, typeof(byte[]));
            return xByte;
        }
    }
}
