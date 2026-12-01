using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace FileManager.Models
{
    public partial class DirectoryNodeModel : ObservableObject
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsExpanded { get; set; } = false;

        [ObservableProperty]
        public partial DirectoryNodeType NodeType { get; set; } = DirectoryNodeType.Folder;
        public Func<DirectoryNodeModel, Task>? DelegateLoadSubDirectories { get; set; } = null;
        public ObservableCollection<DirectoryNodeModel> SubDirectories { get; set; } = [];

        partial void OnIsExpandedChanged(bool value)
        {
            if (value)
            {
                _ = DelegateLoadSubDirectories?.Invoke(this);
            }
        }
    }
}
