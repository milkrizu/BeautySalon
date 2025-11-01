using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Services
{
    public static class MessageBox
    {
        public static async Task Show(string text, Window? owner = null)
        {
            var w = new Window
            {
                Title = "Сообщение",
                Width = 350,
                Height = 180,
                CanResize = false,
                Content = new TextBlock
                {
                    Text = text,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                }
            };
            if (owner != null)
                await w.ShowDialog(owner);
            else
                w.Show();
        }
    }
}
