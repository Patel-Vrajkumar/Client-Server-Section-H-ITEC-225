using System;
using System.IO;
using System.Drawing;
// using Microsoft.VisualBasic; // Add this using directive for Image

namespace CommonLibrary
{
    public enum MessageType { StrMess, PicMess, ConnectMess, PrivateMess }

    public class StringMessage
    {
        public string message { get; set; }
        public string from { get; set; }

    }
    public class PrivateMessage : StringMessage
    {
        public string to { get; set; }
    }
    public class ConnectMessage
    {
        public string username { get; set; }
    }
    public class PictureMessage
    {
        public string imageBase64 { get; set; } // pictures are sent as base64 strings
        public string description { get; set; }
        public string from { get; set; }
    }

    // in order to get Image to work properly, you may need to add a reference to System.Drawing
    // and modify the CommonLibrary.csproj file to include:
    //     <TargetFramework>net8.0-windows</TargetFramework>
    //     <UseWindowsForms>true</UseWindowsForms>

    public static class ImageConvert
    {
        public static Image ConvertBase64ToImage(string base64String)
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(base64String);
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    return Image.FromStream(ms);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Error");
                // txtIncoming.Text += "Error: " + e.Message + "\r\n";
                return null;
            }
        }
        public static string ConvertImageToBase64(string imagePath)
        {
            try
            {
                using (Image image = Image.FromFile(imagePath))
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        image.Save(memoryStream, image.RawFormat);
                        byte[] imageBytes = memoryStream.ToArray();
                        return Convert.ToBase64String(imageBytes);
                    }
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Error");
                // lstServerMessages.Items.Add("Error: " + e.Message);
                return "";
            }
        }
    }

    
       
            
}
