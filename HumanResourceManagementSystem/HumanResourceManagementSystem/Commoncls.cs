using System;
using System.IO;
using System.Windows.Forms;

namespace HumanResourceManagementSystem;

internal static class Commoncls
{
    internal static void setListview(ListView list, string caption, byte icon, ImageList images)
    {
        #region Apply operation changes

        list.Width = 250;
        list.LargeImageList = images;
        list.SmallImageList = images;

        list.Items.Add(new ListViewItem(caption, icon));

        #endregion
    }

    internal static void setCreateDirectory(string folder, string location) => Directory.CreateDirectory(
        Path.Combine(
        location,
        folder));
}
