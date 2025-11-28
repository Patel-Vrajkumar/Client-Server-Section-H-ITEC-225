using CommonLibrary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace ChatClientWpf
{
 public partial class MainWindow : Window
 {
 private TaskClientJSON2025.BackGroundClient? client;
 private string currentUser = "";
 public MainWindow()
 {
 InitializeComponent();
 }
 private void AppendMessage(string text)
 {
 var tb = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap };
 MessagesItems.Items.Add(tb);
 }
 private void UpdateMarkdownPreview(string text)
 {
 var html = Markdown.ToHtml(text);
 MarkdownBrowser.NavigateToString(html);
 }
 private async void Connect_Click(object sender, RoutedEventArgs e)
 {
 client = new TaskClientJSON2025.BackGroundClient(HostText.Text, int.Parse(PortText.Text));
 client.ReceiveHandlerEvent += msg => Dispatcher.Invoke(()=> AppendMessage(msg));
 client.UserListHandlerEvent += users => Dispatcher.Invoke(()=> LoadUsers(users));
 client.PictureHandlerEvent += pic => Dispatcher.Invoke(()=> {
 LastImage.Source = System.Windows.Media.Imaging.BitmapImageFromBytes(System.Convert.FromBase64String(pic.imageBase64));
 AppendMessage($"[Picture from {pic.from}] {pic.description}");
 });
 currentUser = UserText.Text;
 await client.SendConnect(currentUser);
 AppendMessage("Connected.");
 }
 private void LoadUsers(List<string> users)
 {
 UsersList.ItemsSource = null;
 UsersList.ItemsSource = users;
 }
 private async void Send_Click(object sender, RoutedEventArgs e)
 {
 if (client == null) return;
 string text = MessageText.Text;
 if (PrivateCheck.IsChecked==true && UsersList.SelectedItem!=null)
 {
 await client.SendPrivate(text,currentUser,UsersList.SelectedItem.ToString()!);
 }
 else
 {
 await client.SendChat(text,currentUser);
 }
 UpdateMarkdownPreview(text);
 MessageText.Clear();
 }
 private async void SendPicture_Click(object sender, RoutedEventArgs e)
 {
 if (client == null) return;
 string path = ImagePathText.Text;
 if (!File.Exists(path)) { AppendMessage("Image not found"); return; }
 string b64 = ImageConvert.ConvertImageToBase64(path);
 await client.SendPicture(b64,currentUser,System.IO.Path.GetFileName(path));
 }
 }
}

namespace System.Windows.Media.Imaging
{
 public static class BitmapImageHelpers
 {
 public static BitmapImage BitmapImageFromBytes(byte[] bytes)
 {
 using var ms = new MemoryStream(bytes);
 var img = new BitmapImage();
 img.BeginInit();
 img.CacheOption = BitmapCacheOption.OnLoad;
 img.StreamSource = ms;
 img.EndInit();
 img.Freeze();
 return img;
 }
 }
}
