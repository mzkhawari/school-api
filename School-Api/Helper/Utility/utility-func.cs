using System.Drawing;
using System.Drawing.Drawing2D;

namespace SchoolApi.Helper.Utility;
public class UtilityFunc
{

    public static System.Drawing.Image resizeImage(System.Drawing.Image imgToResize, Size size)
    {
        //Get the image current width  
        int sourceWidth = imgToResize.Width;
        //Get the image current height  
        int sourceHeight = imgToResize.Height;
        double nPercent = 0;
        double nPercentW = 0;
        double nPercentH = 0;
        //Calulate  width with new desired size  
        nPercentW = ((double)size.Width / (double)sourceWidth);
        //Calculate height with new desired size  
        nPercentH = ((double)size.Height / (double)sourceHeight);
        if (nPercentH < nPercentW)
            nPercent = nPercentH;
        else
            nPercent = nPercentW;
        //New Width  
        int destWidth = (int)(sourceWidth * nPercent);
        //New Height  
        int destHeight = (int)(sourceHeight * nPercent);
        Bitmap b = new Bitmap(destWidth, destHeight);
        Graphics g = Graphics.FromImage((System.Drawing.Image)b);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        // Draw image with new width and height  
        g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
        g.Dispose();
        return (System.Drawing.Image)b;
    }
}
